// C# 12 supports collection expressions
IReadOnlyList&lt;string> shoppingList = ["catfish", "water",
    "tulips", "blue paint"];

List&lt;string> shoppingListMutable = ["catfish", "water",
    "tulips", "blue paint"];
shoppingListMutable[1] = "bottle of water";
shoppingListMutable.Add("bucket");

// Pre C# 12
IReadOnlyList&lt;string> shoppingList = new List&lt;string> { "catfish",
    "water", "tulips", "blue paint" };

var shoppingListMutable = new List&lt;string> { "catfish", "water",
    "tulips", "blue paint" };