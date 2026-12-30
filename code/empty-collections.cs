// C# 12 supports collection expressions
List&lt;string> emptyList = [];
Dictionary&lt;string, float> emptyDictionary = [];

// read-only empty list
IReadOnlyList&lt;string> empty = [];

// Pre C# 12
var emptyList = new List&lt;string>();
var emptyDictionary = new Dictionary&lt;string, float>();
var empty = Enumerable.Empty&lt;string>();