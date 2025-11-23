# PackageSorter

This project provides a C# implementation of a package sorting function based on size and mass criteria.  
It classifies packages into STANDARD, SPECIAL, or REJECTED categories.  
The repository includes the sorting logic, a console application, and a full NUnit test suite.

## Features

- Correct implementation of the challenge requirements  
- Bulky or heavy packages are classified as SPECIAL  
- Packages that are both bulky and heavy are classified as REJECTED  
- Standard packages are classified as STANDARD  
- Includes NUnit tests covering all major scenarios  
- Uses .NET 8 and a clean, simple structure  

## Sorting Rules

A package is considered bulky if:

- Its volume (width multiplied by height multiplied by length) is greater than or equal to 1,000,000 cubic centimeters  
- Any of its dimensions is greater than or equal to 150 centimeters  

A package is considered heavy if:

- Its mass is greater than or equal to 20 kilograms  

### Decision Table

| Bulky | Heavy | Result   |
|-------|--------|-----------|
| No    | No     | STANDARD  |
| Yes   | No     | SPECIAL   |
| No    | Yes    | SPECIAL   |
| Yes   | Yes    | REJECTED  |