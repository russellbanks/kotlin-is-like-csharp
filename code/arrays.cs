// C# 12 supports collection expressions
string[] shoppingList = ["catfish", "water",
    "tulips", "blue paint"];
shoppingList[1] = "bottle of water";

// Pre C# 12
var shoppingList = new[] { "catfish", "water",
    "tulips", "blue paint" };