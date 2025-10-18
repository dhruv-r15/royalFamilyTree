namespace prjSearchTree
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tree<String> orgChart = new Tree<String>();
            orgChart.Root = new TreeNode<string> { Data = "CEO" };

            var vp = new TreeNode<string> { Data="VP", Parent= orgChart.Root};
            var Manager = new TreeNode<string> { Data="Manager", Parent = orgChart.Root };
            orgChart.Root.Children.AddRange(new[] {vp, Manager});

            var Jeff = new TreeNode<string> { Data = "Director of Jeff", Parent = vp };
            vp.Children.Add(Jeff);

            var John = new TreeNode<string> { Data = "John", Parent = vp };
            vp.Children.Add(John);
            var Kinm = new TreeNode<string> { Data = "Kinm", Parent = Manager };
            Manager.Children.Add(Kinm);

            Console.WriteLine("----- Org Chart Structure ------");
            orgChart.PrintTree(orgChart.Root);
            Console.WriteLine("--------------------------------");

            Console.WriteLine("--------- BFS ------------------");
            List<string> bfsResult = orgChart.BreadthFirstSearch();
            Console.WriteLine(string.Join(" -> ", bfsResult));
            Console.WriteLine();
            Console.WriteLine("------------ DFS ---------------");
            List<string> dfsResult = orgChart.DepthFirstSearch();
            Console.WriteLine(string.Join(" -> ", dfsResult));
        }
    }
}
