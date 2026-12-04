# ClassMetotDemo

A small C# console application that demonstrates how classes and methods work together. It models a simple customer-management scenario: an entity class holds data, and a separate manager class performs operations on it.

## Overview

The project is split into three files, each with a single responsibility:

| File | Role |
| --- | --- |
| `Customer.cs` | Entity class with the properties `Id`, `Name`, `Surname`, `YearOfBirth` and `AccountNo` |
| `CustomerManager.cs` | Business class with `Add`, `ListCustomer` and `Delete` methods |
| `Program.cs` | Entry point: creates customer objects, puts them in an array and calls the manager's methods |

## Concepts demonstrated

- Defining a class with auto-implemented properties
- Creating and populating objects
- Storing objects in an array and iterating with `foreach`
- Separating data (entity) from behavior (manager)
- Passing objects and arrays as method parameters

## Tech stack

- C#
- .NET 6 (console application)

## Getting started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (the project targets `net6.0`; change `TargetFramework` in `ClassMetotDemo.csproj` if you want to use a newer version)

### Run

```bash
git clone https://github.com/<your-username>/ClassMetotDemo.git
cd ClassMetotDemo
dotnet run --project ClassMetotDemo
```

The program prints a message for each customer that is added, lists all customers, and then prints a message for each customer that is deleted. No data is persisted; the manager methods only write to the console.

## Possible next steps

- Store customers in a `List<Customer>` instead of an array
- Add validation (for example, checking the year of birth)
- Replace console output with a real data store
