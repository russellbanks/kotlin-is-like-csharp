// C# 14 supports extension members, including properties
public static class Extensions
{
    extension(List&lt;int> list)
    {
        public int Middle => list[list.Count / 2];

        public void Swap(int idx1, int idx2)
        {
            var temp = list[idx1];
            list[idx1] = list[idx2];
            list[idx2] = temp;
        }
    }
}

var list = new List&lt;int> { 1, 5, 3 };
list.Swap(0, 2);
// [ 3, 5, 1 ]
var middle = list.Middle;
// 5

// Pre C# 14 only supports extension methods
public static class Extensions
{
    public static void Swap(this List&lt;int> list, int idx1, int idx2)
    {
        var temp = list[idx1];
        list[idx1] = list[idx2];
        list[idx2] = temp;
    }
}
