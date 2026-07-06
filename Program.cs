using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< HEAD
using System.Diagnostics;
using System.Collections;
using Data_Structures;
using System.Security.Cryptography;



namespace Data_Structures
{

    public class Graph
    {
        public enum enGraphDirectionType { Direction, unDirection}

        private int[,] _adjacencyMatrix;

        private Dictionary<string, int> _vertexDictionary;

        private int _numberOfVertices;
        private enGraphDirectionType _GraphDirectionType = enGraphDirectionType.unDirection;

        public Graph(List<string>vertices,enGraphDirectionType GraphDirectionType)
        {
            _GraphDirectionType = GraphDirectionType;

            _numberOfVertices=vertices.Count;

            _adjacencyMatrix = new int[_numberOfVertices, _numberOfVertices];

            _vertexDictionary = new Dictionary<string, int>();

            for(int i = 0; i< vertices.Count; i++)
            {
                _vertexDictionary[vertices[i]] = i;
            }
        }


        public void AddEdge(string source, string destination, int weight)
        {
            if( _vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
            {
                int sourceIndex = _vertexDictionary[source];
                int destinationIndex = _vertexDictionary[destination];

                _adjacencyMatrix[sourceIndex , destinationIndex] = weight;

                if(_GraphDirectionType == enGraphDirectionType.unDirection)
                {
                    _adjacencyMatrix[destinationIndex,sourceIndex] = weight;
                }
            }
            else
            {
                Console.WriteLine($"\nIgnored: Invalid vertices.{source} ==> {destination}\n");
            }
        }


        public void DisplayGraph(string Message)
        {
            Console.WriteLine("\n" + Message + "\n");

            Console.Write(" ");
            foreach(var vertex in _vertexDictionary.Keys)
            {
                Console.Write(vertex + " ");
            }
            Console.WriteLine();

            foreach(var source in _vertexDictionary)
            {
                Console.Write(source.Key + " ");

                for(int j = 0; j < _numberOfVertices; j++)
                {
                    Console.Write(_adjacencyMatrix[source.Value,j] + " ");
                }
                Console.WriteLine();
            }
           
        }

        public bool IsEdge(string source, string destination)
        {
           if(_vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
            {
                int sourceIndex = _vertexDictionary[source];
                int destinationIndex = _vertexDictionary[destination];  

                return _adjacencyMatrix[sourceIndex,destinationIndex] > 0;
            }
           return false;
        }

        public int GetOutDegree(string vertex)
        {
            int degree = 0;

            if( _vertexDictionary.ContainsKey(vertex) )
            {
                int vertexIndex = _vertexDictionary[vertex];
                for( int i  = 0; i < _numberOfVertices; i++)
                {
                    if (_adjacencyMatrix[vertexIndex,i] > 0)
                        degree++;
                }
            }
            return degree;
        }
    }


    public class SimpleDictionary<TKey, TValue> : IDictionary<TKey, TValue>
    {
        private List<KeyValuePair<TKey, TValue>> _list = new List<KeyValuePair<TKey, TValue>>();


        public TValue this[TKey key]
        {
            get
            {
                foreach (var kvp in _list)
                {
                    if (Equals(kvp.Key, key))
                    {
                        return kvp.Value;
                    }
                }
                throw new KeyNotFoundException($"The given key '{key}' was not present in the dictionary.");
            }
            set
            {
                bool found = false;
                for (int i = 0; i < _list.Count; i++)
                {
                    if (Equals(_list[i].Key, key))
                    {
                        _list[i] = new KeyValuePair<TKey, TValue>(key, value);
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    _list.Add(new KeyValuePair<TKey, TValue>(key, value));
                }
            }
        }


        public ICollection<TKey> Keys => _list.ConvertAll(kvp => kvp.Key);


        public ICollection<TValue> Values => _list.ConvertAll(kvp => kvp.Value);


        public int Count => _list.Count;


        public bool IsReadOnly => false;


        public void Add(TKey key, TValue value)
        {
            foreach (var kvp in _list)
            {
                if (Equals(kvp.Key, key))
                {
                    throw new ArgumentException("An element with the same key already exists.");
                }
            }
            _list.Add(new KeyValuePair<TKey, TValue>(key, value));
        }


        public void Add(KeyValuePair<TKey, TValue> item)
        {
            Add(item.Key, item.Value);
        }


        public void Clear()
        {
            _list.Clear();
        }


        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            return _list.Contains(item);
        }


        public bool ContainsKey(TKey key)
        {
            foreach (var kvp in _list)
            {
                if (Equals(kvp.Key, key))
                {
                    return true;
                }
            }
            return false;
        }


        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            _list.CopyTo(array, arrayIndex);
        }


        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return _list.GetEnumerator();
        }


        public bool Remove(TKey key)
        {
            for (int i = 0; i < _list.Count; i++)
            {
                if (Equals(_list[i].Key, key))
                {
                    _list.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }


        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            return _list.Remove(item);
        }


        public bool TryGetValue(TKey key, out TValue value)
        {
            foreach (var kvp in _list)
            {
                if (Equals(kvp.Key, key))
                {
                    value = kvp.Value;
                    return true;
                }
            }
            value = default;
            return false;
        }


        IEnumerator IEnumerable.GetEnumerator()
        {
            return _list.GetEnumerator();
        }
    }

    public class TreeNode<T>
    {
        public T Value { get; set; }

        public List<TreeNode<T>> Children { get; set; }

        public TreeNode(T value)
        {
            this.Value = value;
            Children = new List<TreeNode<T>>();
        }

        public void AddChild(TreeNode<T> child)
        {
            Children.Add(child);
        }


        public TreeNode<T> Find(T value)
        {
            if (EqualityComparer<T>.Default.Equals(value, Value))
                return this;

            foreach (var child in Children)
            {
                var found = child.Find(value);
                if (found != null)
                    return found;
            }
            return null;
        }
    }

    public class Tree<T>
        {
            public TreeNode<T> Root { get; private set; }

            public Tree(T rootValue)
            {
                Root = new TreeNode<T>(rootValue);
            }

            public void PrintTree(string indent = " ")
            {
                PrintTree(this.Root, indent);
            }
            private static void PrintTree<T>(TreeNode<T> node, string indent = "  ")
            {
                Console.WriteLine(indent + node.Value);
                foreach (var child in node.Children)
                {
                    PrintTree(child, indent + "  ");
                }
            }
            public TreeNode<T> Find(T value)
            {
                return Root?.Find(value);
            }
        }

    public class BinaryTreeNode<T>
    {
        public T Value { get; set; }
        public BinaryTreeNode<T> Left { get; set; }
        public BinaryTreeNode<T> Right { get; set; }

        public BinaryTreeNode(T value)
        {
            Value = value;
            Left = null; 
            Right = null;
        }

    }

    public class BinaryTree<T>
    {

        public BinaryTreeNode<T> Root { get; private set; }

        public BinaryTree()
        {
            Root = null;
        }


        public void Insert( T value)
        {

            var newNode = new BinaryTreeNode<T>(value);
            if(Root == null)
            {
                Root = newNode;
                return;
            }

            Queue<BinaryTreeNode<T>> queue = new Queue<BinaryTreeNode<T>>();
            queue.Enqueue(Root);

            while(queue.Count > 0)
            {
                var Current = queue.Dequeue();

                if(Current.Left == null)
                {
                    Current.Left = newNode;
                    break;
                }else
                {
                    queue.Enqueue(Current.Left);
                }

                if(Current.Right == null)
                {
                    Current.Right = newNode;
                    break;
                }else
                {
                    queue.Enqueue(Current.Right);
                }
            }

        }

        public void PrintTree()
        {
            PrintTree(Root, 0);
        }

        private void PrintTree(BinaryTreeNode<T> root, int space)
        {
            int Count = 10;
            if (root == null)
                return;

            space += Count;
            PrintTree(root.Right, space);

            Console.WriteLine();
            for (int i = Count; i < space; i++)
                Console.Write(" ");
            Console.WriteLine(root.Value);

            PrintTree(root.Left, space);
        }
     
        private void PreOrderTraversal(BinaryTreeNode<T> node)
        {

            if(node !=  null)
            {
                Console.WriteLine(node.Value + " ");
                PreOrderTraversal(node.Left);
                PreOrderTraversal(node.Right);
            }
        }
        public void PreOrderTraversal()
        {
            PreOrderTraversal(Root);
            Console.WriteLine();
        }
    }

   class Program
   {


       public static int CalculateSum(TreeNode<int> node)
            {
                // 1. نبدأ بإنشاء متغير يحمل قيمة العقدة الحالية التي يقف عليها المعالج
                int sum = node.Value;

                // 2. هنا نريد عمل حلقة تمر على كل الأبناء (node.Children)
                foreach (var child in node.Children)
                {
                    sum += CalculateSum(child);
                }

                return sum;
            }
       public static TreeNode<int> FindNode(TreeNode<int> currentNode, int targetValue)
            {
                // 1. الفحص الأول المباشر: هل العقدة الحالية التي أقف عليها هي المطلوبة؟
                if (currentNode.Value == targetValue)
                {
                    return currentNode; // وجدناها! نعيد الكائن فوراً
                }

                // 2. إذا لم تكن هي، نمر على جميع أبنائها للبحث داخلهم
                foreach (var child in currentNode.Children)
                {
                    // نستدعي الدالة نفسها لتبحث في فرع هذا الابن
                    TreeNode<int> foundNode = FindNode(child, targetValue);

                    // إذا عادت الدالة بكائن (يعني ليس null)، فهذا يعني أنها وجدته في الأسفل!
                    if (foundNode != null)
                    {
                        return foundNode; // ننقل الكائن للأعلى ونخرجه
                    }
                }

                // 3. إذا فتشنا العقدة وأبناءها وأحفادها ولم نجد شيئاً؟
                return null;
            }


       static void Main(string[] args)
       {
            List<string> vertices = new List<string> { "A", "B", "C", "D", "E" };

            Graph graph1 = new Graph(vertices, Graph.enGraphDirectionType.unDirection);

            graph1.AddEdge("A", "B", 1);
            graph1.AddEdge("A", "C", 1);
            graph1.AddEdge("B", "D", 1);
            graph1.AddEdge("C", "D", 1);
            graph1.AddEdge("B", "E", 1);
            graph1.AddEdge("D", "E", 1);

            graph1.DisplayGraph("Adjacency Matrix for Example (Undirected Graph):");


            Graph graph2 = new Graph(vertices, Graph.enGraphDirectionType.Direction);

            
            graph2.AddEdge("A", "B", 1);
            graph2.AddEdge("A", "C", 1);
            graph2.AddEdge("B", "D", 1);
            graph2.AddEdge("C", "D", 1);
            graph2.AddEdge("B", "E", 1);
            graph2.AddEdge("D", "E", 1);

            graph2.DisplayGraph("Adjacency Matrix for Example 2 (directed Graph):");
            //  Console.WriteLine(CalculateSum(numberTree.Root));

            Console.WriteLine("\nIs there an edge between A and B in Graph? "+ graph2.IsEdge("A","B"));
            Console.ReadKey();
       }
   }

   

=======

namespace DataStructures_List
{
    // Data Structure: List (Dynamic Array)
    // Topics Covered: List<T>, Lambda Expressions, RemoveAll(), ForEach(), Logical Operators
    public class Program
    {
        public static void Main(string[] args)
        {

            //  Exercise 1: System Device Status Filtering
            Console.WriteLine("--- Exercise 1: Device Status Filtering ---");

            List<string> deviceStatus = new List<string> { "Online", "Offline", "Maintenance", "Unknown", "Online" };

            // Task: Remove all devices with "Online" status
            deviceStatus.RemoveAll(status => status == "Online");

            // Task: Display the remaining items with an "Alert: " prefix using ForEach
            deviceStatus.ForEach(status => Console.WriteLine($"Alert: {status}"));

            Console.WriteLine("\n-------------------------------------------");


            // Exercise 2: Image Files Filtering (Overcoming the Logical Trap)
            Console.WriteLine("--- Exercise 2: Image Files Filtering (Logical Trap) ---");

            List<string> files = new List<string> { "report.pdf", "image1.jpg", "data.xlsx", "image2.png", "virus.exe" };

            // Logic: Remove the file ONLY if it does NOT end with ".jpg" AND does NOT end with ".png"
            // Using && ensures that valid image extensions are preserved.
            files.RemoveAll(file => !file.EndsWith(".jpg") && !file.EndsWith(".png"));

            // Display the filtered valid image files
            files.ForEach(file => Console.WriteLine($"Valid Image File: {file}"));

            Console.WriteLine("\n-------------------------------------------");


            //  Exercise 3: IT Department Payroll Management
            Console.WriteLine("--- Exercise 3: IT Payroll Management ---");

            List<int> salaries = new List<int> { 4500, 7000, 3200, 12000, 5000, 2800 };

            // Task: Remove salaries lower than 3000 OR higher than 10000
            salaries.RemoveAll(salary => salary < 3000 || salary > 10000);

            // Task: Display remaining salaries after adding a 500 SAR IT allowance inside ForEach
            salaries.ForEach(salary => Console.WriteLine($"Salary after IT Allowance: {salary + 500} SAR"));

            Console.WriteLine("\n===========================================");
            Console.ReadLine(); // Keeps the console screen open during local debugging
        }
    }
>>>>>>> 2ec1344fead4812c092824d6c6fe4dbaf74943dd
}
