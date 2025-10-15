# CRUDStoredProcedure.Tests

Integration tests for the Student Management System stored procedure.

## Setup

Before running the tests, you need to create an `appsettings.json` file in this directory:

1. Copy `appsettings.json.example` to `appsettings.json`:
   ```bash
   cp appsettings.json.example appsettings.json
   ```

2. Update the connection string in `appsettings.json` to point to your test database:
   ```json
   {
     "ConnectionStrings": {
       "dbConnection": "Data Source=.; Initial Catalog=TestingDB; Integrated Security=True; persist security info=True;"
     }
   }
   ```

3. Ensure your database has the `GetStudentDetails` stored procedure deployed (located in `../Database/GetStudentDetails.sql`)

4. Optionally, you can populate the database with test data using `../Database/TestData.sql`

## Running Tests

Run all tests:
```bash
dotnet test
```

Run tests with verbose output:
```bash
dotnet test --logger "console;verbosity=detailed"
```

## Test Coverage

The test suite covers:
- **GetStudentDetails/GetStudentData**: Calculated fields (Age, AgeCategory, DaysSinceJoining, EnrollmentStatus)
- **AddStudent Validation**: Minimum age 16, email uniqueness, no future joining dates
- **UpdateStudent Validation**: Age requirements, email uniqueness, joining date immutability after 30 days
- **DeleteStudent Business Rules**: Cannot delete students within 7 days of joining

All tests integrate with the existing `StudentRepository` implementation.
