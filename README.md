# Gilded Rose starting position in C# xUnit

## Build the project

Use your normal build tools to build the projects in Debug mode.
For example, you can use the `dotnet` command line tool:

``` cmd
dotnet build GildedRose.sln -c Debug
```

## Run the Gilded Rose program

Open in your favourite IDE (Visual Studio recommended) and set the `GildedRose.Console` project as the startup project.
Then run the program to see the output.

## Run all the unit tests

``` cmd
dotnet test
```

## Thoughts on test

- It's not stated in the rules whether special items such as Aged Brie can be "Conjured", so I've assumed they can't.
- I considered passing-in all items and their rules into GildedRoseService so it doesn't store any hard coded rule data. This made the tests difficult to map to the requirements, so I decided against it in this case. Ideally GildedRoseService has no reference to specific items or their rules, and the tests exhaust all possible rule configurations.
- Ideally the items and their rules are stored in a database and configuration is stored in a config file. For the sake of this exercise I've hardcoded them.
- The biggest challenge was decomposing the rules into smaller units. This resulted in adding quite a few enums which bloated the implementation.
- There's no mention of making the app more user-friendly, ideally there would be a UI to display the items and their quality, an API to update the items, and a database to store the items and their rules. For the sake of this exercise I've kept it simple.