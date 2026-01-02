# Apply Project Management Migration to Database
$server = "DESKTOP-VA9S9IU\SQLEXPRESS"
$database = "aicompanion"
$username = "sa"
$password = "123456"

$sql = @"
-- Create Projects table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects')
BEGIN
    CREATE TABLE Projects (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Description NVARCHAR(2000) NULL,
        RepositoryUrl NVARCHAR(500) NULL,
        LocalCodePath NVARCHAR(500) NULL,
        TeamName NVARCHAR(100) NULL,
        Status INT NOT NULL DEFAULT 0,
        Priority INT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL,
        UpdatedAt DATETIME2 NOT NULL,
        DeletedAt DATETIME2 NULL
    );

    -- Create indexes
    CREATE INDEX IX_Projects_Status ON Projects(Status);
    CREATE INDEX IX_Projects_TeamName ON Projects(TeamName);
    CREATE INDEX IX_Projects_Priority ON Projects(Priority);
    CREATE INDEX IX_Projects_DeletedAt ON Projects(DeletedAt);

    PRINT 'Projects table created successfully';
END
ELSE
BEGIN
    PRINT 'Projects table already exists';
END

-- Add ProjectId column to tasks table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('tasks') AND name = 'ProjectId')
BEGIN
    ALTER TABLE tasks ADD ProjectId INT NULL;

    -- Create index
    CREATE INDEX IX_tasks_ProjectId ON tasks(ProjectId);

    -- Add foreign key
    ALTER TABLE tasks
    ADD CONSTRAINT FK_tasks_Projects_ProjectId
    FOREIGN KEY (ProjectId) REFERENCES Projects(Id)
    ON DELETE SET NULL;

    PRINT 'ProjectId column added to tasks table successfully';
END
ELSE
BEGIN
    PRINT 'ProjectId column already exists in tasks table';
END

PRINT 'Migration completed successfully!';
"@

try {
    $connectionString = "Server=$server;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;"

    Write-Host "Connecting to database: $database on $server" -ForegroundColor Cyan

    # Execute SQL using sqlcmd
    $sql | sqlcmd -S $server -d $database -U $username -P $password -C

    if ($LASTEXITCODE -eq 0) {
        Write-Host "`nMigration applied successfully!" -ForegroundColor Green
    } else {
        Write-Host "`nMigration failed with exit code: $LASTEXITCODE" -ForegroundColor Red
    }
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
    exit 1
}
