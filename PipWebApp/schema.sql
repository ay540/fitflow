PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DisplayName TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Roles (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS UserRoles (
    UserId INTEGER NOT NULL,
    RoleId INTEGER NOT NULL,
    PRIMARY KEY (UserId, RoleId),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Goals (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS DifficultyLevels (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    SortOrder INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS MuscleGroups (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Equipment (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS WorkoutPlans (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Goal TEXT NOT NULL,
    Level TEXT NOT NULL,
    DurationWeeks INTEGER NOT NULL,
    Description TEXT NOT NULL DEFAULT '',
    IsFeatured INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    GoalId INTEGER,
    DifficultyLevelId INTEGER,
    FOREIGN KEY (GoalId) REFERENCES Goals(Id),
    FOREIGN KEY (DifficultyLevelId) REFERENCES DifficultyLevels(Id)
);

CREATE TABLE IF NOT EXISTS Exercises (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    MuscleGroup TEXT NOT NULL,
    Difficulty TEXT NOT NULL,
    DurationMinutes INTEGER NOT NULL,
    IsFavorite INTEGER NOT NULL DEFAULT 0,
    MuscleGroupId INTEGER,
    EquipmentId INTEGER,
    DifficultyLevelId INTEGER,
    FOREIGN KEY (MuscleGroupId) REFERENCES MuscleGroups(Id),
    FOREIGN KEY (EquipmentId) REFERENCES Equipment(Id),
    FOREIGN KEY (DifficultyLevelId) REFERENCES DifficultyLevels(Id)
);

CREATE TABLE IF NOT EXISTS PlanExercises (
    PlanId INTEGER NOT NULL,
    ExerciseId INTEGER NOT NULL,
    Position INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY (PlanId, ExerciseId),
    FOREIGN KEY (PlanId) REFERENCES WorkoutPlans(Id) ON DELETE CASCADE,
    FOREIGN KEY (ExerciseId) REFERENCES Exercises(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS WorkoutSessions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    PlanId INTEGER NOT NULL,
    StartedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CompletedAt TEXT,
    Status TEXT NOT NULL DEFAULT 'planned',
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (PlanId) REFERENCES WorkoutPlans(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS SessionExercises (
    SessionId INTEGER NOT NULL,
    ExerciseId INTEGER NOT NULL,
    Completed INTEGER NOT NULL DEFAULT 0,
    Repetitions INTEGER NOT NULL DEFAULT 0,
    WeightKg REAL,
    PRIMARY KEY (SessionId, ExerciseId),
    FOREIGN KEY (SessionId) REFERENCES WorkoutSessions(Id) ON DELETE CASCADE,
    FOREIGN KEY (ExerciseId) REFERENCES Exercises(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Favorites (
    UserId INTEGER NOT NULL,
    ExerciseId INTEGER NOT NULL,
    CreatedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (UserId, ExerciseId),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (ExerciseId) REFERENCES Exercises(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS ProgressEntries (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    RecordedAt TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    WeightKg REAL,
    BodyFatPercent REAL,
    Notes TEXT NOT NULL DEFAULT '',
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

INSERT OR IGNORE INTO Users(Id, DisplayName, Email)
VALUES (1, 'Амир Хасанов', 'amir.hasanov@fitflow.local');

INSERT OR IGNORE INTO Roles(Id, Name)
VALUES (1, 'Пользователь'), (2, 'Тренер');

INSERT OR IGNORE INTO UserRoles(UserId, RoleId)
VALUES (1, 1);

INSERT OR IGNORE INTO Goals(Id, Name, Description)
VALUES
    (1, 'Общая форма', 'Регулярные тренировки для поддержания тонуса.'),
    (2, 'Сила', 'Постепенное увеличение силовых показателей.'),
    (3, 'Кардио', 'Развитие выносливости и работы сердечно-сосудистой системы.');

INSERT OR IGNORE INTO DifficultyLevels(Id, Name, SortOrder)
VALUES (1, 'Начальный', 1), (2, 'Средний', 2), (3, 'Продвинутый', 3);

INSERT OR IGNORE INTO MuscleGroups(Id, Name)
VALUES (1, 'Все тело'), (2, 'Плечи'), (3, 'Кардио'), (4, 'Гибкость');

INSERT OR IGNORE INTO Equipment(Id, Name)
VALUES (1, 'Без оборудования'), (2, 'Коврик'), (3, 'Гантели'), (4, 'Беговая дорожка');

INSERT OR IGNORE INTO Exercises(Id, Name, MuscleGroup, Difficulty, DurationMinutes, IsFavorite)
VALUES
    (1, 'Силовая база', 'Все тело', 'Средний', 35, 1),
    (2, 'Мобильность плеч', 'Плечи', 'Начальный', 15, 0),
    (3, 'Интервальный бег', 'Кардио', 'Продвинутый', 30, 1),
    (4, 'Растяжка после тренировки', 'Гибкость', 'Начальный', 12, 0);

UPDATE Exercises SET MuscleGroupId = CASE Id WHEN 1 THEN 1 WHEN 2 THEN 2 WHEN 3 THEN 3 WHEN 4 THEN 4 END,
    EquipmentId = CASE Id WHEN 1 THEN 3 WHEN 2 THEN 1 WHEN 3 THEN 4 WHEN 4 THEN 2 END,
    DifficultyLevelId = CASE Id WHEN 1 THEN 2 WHEN 2 THEN 1 WHEN 3 THEN 3 WHEN 4 THEN 1 END
    WHERE Id IN (1, 2, 3, 4);

INSERT OR IGNORE INTO WorkoutPlans(Id, Name, Goal, Level, DurationWeeks, Description)
VALUES
    (1, 'Старт без перегрузки', 'Общая форма', 'Начальный', 4, 'Мягкий план для возвращения к регулярным занятиям.'),
    (2, 'Сильное тело', 'Сила', 'Средний', 8, 'Три тренировки в неделю с постепенным увеличением нагрузки.'),
    (3, 'Выносливость 5K', 'Кардио', 'Продвинутый', 6, 'Интервалы и восстановление для подготовки к забегу.');

UPDATE WorkoutPlans SET GoalId = CASE Id WHEN 1 THEN 1 WHEN 2 THEN 2 WHEN 3 THEN 3 END,
    DifficultyLevelId = CASE Id WHEN 1 THEN 1 WHEN 2 THEN 2 WHEN 3 THEN 3 END
    WHERE Id IN (1, 2, 3);

INSERT OR IGNORE INTO PlanExercises(PlanId, ExerciseId, Position)
VALUES (1, 1, 1), (1, 2, 2), (1, 4, 3), (2, 1, 1), (2, 2, 2), (3, 3, 1), (3, 4, 2);

INSERT OR IGNORE INTO WorkoutSessions(Id, UserId, PlanId, Status)
VALUES (1, 1, 1, 'completed'), (2, 1, 2, 'planned');

INSERT OR IGNORE INTO SessionExercises(SessionId, ExerciseId, Completed, Repetitions, WeightKg)
VALUES (1, 1, 1, 12, 8.0), (1, 2, 1, 10, NULL), (2, 1, 0, 0, NULL);

INSERT OR IGNORE INTO Favorites(UserId, ExerciseId)
VALUES (1, 1), (1, 3);

INSERT OR IGNORE INTO ProgressEntries(Id, UserId, WeightKg, BodyFatPercent, Notes)
VALUES (1, 1, 78.5, 18.0, 'Начальная точка измерений.');
