/*
Student: Wilkerson
Date: [Current Date]
Course: IT415 - Data Structures & Algorithms

Reflection (150-200 words):

What does the rotation accomplish in the AVL tree?
The rotation in an AVL tree rebalances the tree when it becomes unbalanced due to insertions or deletions. In our specific case with nodes 10, 20, 30, the tree becomes right-heavy with a balance factor of -2 at the root. The left rotation restores balance by making 20 the new root, with 10 as its left child and 30 as its right child. This reduces the tree height from 3 to 2, ensuring that search, insertion, and deletion operations maintain O(log n) time complexity. Without rotation, the tree would degenerate into a linked list with O(n) performance, defeating the purpose of using a balanced BST.

What does Heapify accomplish in the array?
Heapify transforms an arbitrary array into a valid min-heap by ensuring the heap property where every parent node is smaller than or equal to its children. Starting from the last non-leaf node and working backwards, it compares each parent with its children and performs swaps when necessary. This O(n) operation creates a structure where the smallest element is always at the root, enabling efficient priority queue operations like extract-min in O(log n) time. The array {4, 10, 3, 5, 1} becomes {1, 4, 3, 5, 10} after heapification.

How do these operations improve efficiency?
Both operations are fundamental maintenance routines that preserve the efficiency guarantees of their respective data structures. AVL rotations keep the tree balanced, ensuring O(log n) time for all dictionary operations. Heapify enables efficient priority queue implementations where we can repeatedly access and remove the minimum element while maintaining the heap structure. These balancing mechanisms are crucial for scalable applications handling large datasets, as they prevent performance degradation over time.
*/

using System;
using System.Collections.Generic;

class Lab7_Balancing_Wilkerson
{
    // Part A: AVL Rotation

    class TreeNode
    {
        public int Value { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        public TreeNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    static TreeNode BuildSkewedTree()
    {
        Console.WriteLine("Building skewed BST with values: 10, 20, 30");
        TreeNode root = new TreeNode(10);
        root.Right = new TreeNode(20);
        root.Right.Right = new TreeNode(30);
        return root;
    }

    static TreeNode RotateLeft(TreeNode root)
    {
        if (root == null || root.Right == null)
            return root;

        Console.WriteLine($"Performing left rotation: {root.Value} -> {root.Right.Value} becomes new root");

        TreeNode newRoot = root.Right;
        root.Right = newRoot.Left;
        newRoot.Left = root;

        return newRoot;
    }

    static int GetHeight(TreeNode node)
    {
        if (node == null) return 0;
        return 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
    }

    static int GetBalanceFactor(TreeNode node)
    {
        if (node == null) return 0;
        return GetHeight(node.Left) - GetHeight(node.Right);
    }

    static void PrintTree(TreeNode root, string prefix = "", bool isLeft = true)
    {
        if (root != null)
        {
            Console.WriteLine(prefix + (isLeft ? "├── " : "└── ") +
                            root.Value + " (BF: " + GetBalanceFactor(root) + ")");
            PrintTree(root.Left, prefix + (isLeft ? "│   " : "    "), true);
            PrintTree(root.Right, prefix + (isLeft ? "│   " : "    "), false);
        }
    }

    // Part B: Heapify

    static void Heapify(int[] arr)
    {
        int n = arr.Length;
        Console.WriteLine($"Heapifying array with {n} elements...");

        // Start from the last non-leaf node and work backwards
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            Sink(arr, n, i);
        }
    }

    static void Sink(int[] arr, int n, int i)
    {
        int smallest = i; // Initialize smallest as root
        int left = 2 * i + 1;
        int right = 2 * i + 2;

        // If left child is smaller than root
        if (left < n && arr[left] < arr[smallest])
            smallest = left;

        // If right child is smaller than current smallest
        if (right < n && arr[right] < arr[smallest])
            smallest = right;

        // If smallest is not root
        if (smallest != i)
        {
            Console.WriteLine($"  Swapping {arr[i]} and {arr[smallest]}");

            // Swap
            int temp = arr[i];
            arr[i] = arr[smallest];
            arr[smallest] = temp;

            // Recursively heapify the affected sub-tree
            Sink(arr, n, smallest);
        }
    }

    static void PrintArray(int[] arr, string label = "")
    {
        if (!string.IsNullOrEmpty(label))
            Console.Write(label + ": ");
        Console.WriteLine("[" + string.Join(", ", arr) + "]");
    }

    static bool IsMinHeap(int[] arr)
    {
        for (int i = 0; i < arr.Length / 2; i++)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < arr.Length && arr[i] > arr[left])
                return false;
            if (right < arr.Length && arr[i] > arr[right])
                return false;
        }
        return true;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=========================================");
        Console.WriteLine("Lab 7: AVL Rotations & Heapify - Wilkerson");
        Console.WriteLine("=========================================\n");

        Console.WriteLine("=== Part A: AVL Rotation ===");

        // Build and print original skewed tree
        TreeNode root = BuildSkewedTree();
        Console.WriteLine("\nTree Structure Before Rotation:");
        PrintTree(root);
        Console.WriteLine($"Tree Height Before: {GetHeight(root)}");
        Console.WriteLine($"Root Balance Factor Before: {GetBalanceFactor(root)}");

        // Perform left rotation and print result
        root = RotateLeft(root);
        Console.WriteLine("\nTree Structure After Left Rotation:");
        PrintTree(root);
        Console.WriteLine($"Tree Height After: {GetHeight(root)}");
        Console.WriteLine($"Root Balance Factor After: {GetBalanceFactor(root)}");

        Console.WriteLine("\n=== Part B: Heapify ===");

        int[] arr = { 4, 10, 3, 5, 1 };
        PrintArray(arr, "Original Array");
        Console.WriteLine($"Is min-heap before: {IsMinHeap(arr)}");

        Heapify(arr);
        Console.WriteLine();
        PrintArray(arr, "After Heapify");
        Console.WriteLine($"Is min-heap after: {IsMinHeap(arr)}");

        // Demonstrate the min-heap property
        Console.WriteLine("\nMin-Heap Verification:");
        Console.WriteLine($"Root element (minimum): {arr[0]}");
        for (int i = 0; i < arr.Length / 2; i++)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            Console.Write($"Node {arr[i]} -> ");
            if (left < arr.Length)
                Console.Write($"Left: {arr[left]} ");
            if (right < arr.Length)
                Console.Write($"Right: {arr[right]}");
            Console.WriteLine();
        }

        Console.WriteLine("\n=========================================");
        Console.WriteLine("Lab 7 Complete - Wilkerson");
        Console.WriteLine("=========================================");
    }
}