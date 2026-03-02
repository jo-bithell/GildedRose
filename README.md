# Gilded Rose starting position in C# xUnit

## Build the project

Use your normal build tools to build the projects in Debug mode.
For example, you can use the `dotnet` command line tool:

``` cmd
dotnet build GildedRose.sln -c Debug
```

## Run the Gilded Rose program

Open in your favourite IDE (Visual Studio recommended) and set the `GildedRose` project as the startup project.
Then run the program to see the output.

## Run all the unit tests

``` cmd
dotnet test
```

## Thoughts on test

- I've implemented this such that rules are de-normalized and can be considered independently from items. I chose this over creating classes which inherit from Item to allow for a future scenario where there are far more special items and rules need to be reusable across them. This also allows for multiple rules to stack and interact, though some further adjustments would be needed to meet full functionality in that regard.
- Ideally the items and their rules are stored in a database and configuration is stored in a config file. For the sake of this exercise I've hardcoded them.
- It's not stated in the rules whether special items such as Aged Brie can be "Conjured", so I've assumed they can't.
