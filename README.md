# C# JSON NuGet Task

## Project Description

This project is a C# Console Application that demonstrates how to read JSON files, deserialize JSON data into C# objects, use loops to output all entries, and apply inheritance to create specialized user types.

## Technologies Used

- C#
- .NET Console Application
- Newtonsoft.Json NuGet Package
- JSON
- GitHub

## Implemented Tasks

### Task 1: Manual JSON File

Created a manual JSON file called `users.json` containing multiple user entries.

### Task 2: Add New Entries to JSON

Added several users to the JSON file with name, age, and city data.

### Task 3: Deserialize JSON Data

Used `JsonConvert.DeserializeObject<List<User>>()` to deserialize the JSON data into C# objects.

### Task 4: Loop Through Data

Used a `foreach` loop to display every user from the JSON file in the console.

### Task 5: Inheritance

Created a base class called `User`.

Created specialized user types using inheritance:

- `AdminUser`
- `RegularUser`
- `ModeratorUser`

### Task 6: User Types JSON File

Created a second JSON file called `user_types.json`.

This file contains users with different roles, such as Admin, Regular User, and Moderator.

The program deserializes this file and outputs the user type information to the console.

## How to Run the Project

1. Clone or download the project.
2. Open the project folder in Terminal.
3. Restore packages:

```bash
dotnet restore