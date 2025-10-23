using System;
using System.Collections.Generic;
using System.Linq;

namespace DoublyLinkedListApp
{
    public class Node<T> where T : IComparable<T>
    {
        public T Data { get; set; }
        public Node<T> Next { get; set; }
        public Node<T> Previous { get; set; }

        public Node(T data)
        {
            Data = data;
            Next = null;
            Previous = null;
        }
    }

    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        private Node<T> head;
        private Node<T> tail;

        public void AddOrdered(T data)
        {
            Node<T> newNode = new Node<T>(data);

            if (head == null)
            {
                head = tail = newNode;
                return;
            }

            Node<T> current = head;
            while (current != null && current.Data.CompareTo(data) < 0)
                current = current.Next;

            if (current == head)
            {
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
            }
            else if (current == null)
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            else
            {
                newNode.Next = current;
                newNode.Previous = current.Previous;
                current.Previous.Next = newNode;
                current.Previous = newNode;
            }
        }

        public void ShowForward()
        {
            Node<T> current = head;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        public void ShowBackward()
        {
            Node<T> current = tail;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Previous;
            }
            Console.WriteLine();
        }

        public void SortDescending()
        {
            if (head == null) return;

            Node<T> current = head;
            List<T> list = new List<T>();
            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }
            list.Sort();
            list.Reverse();

            head = tail = null;
            foreach (var item in list)
                AddToEnd(item);
        }

        private void AddToEnd(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
        }

        public void ShowModes()
        {
            if (head == null)
            {
                Console.WriteLine("Lista vacía.");
                return;
            }

            Dictionary<T, int> count = new Dictionary<T, int>();
            Node<T> current = head;

            while (current != null)
            {
                if (count.ContainsKey(current.Data))
                    count[current.Data]++;
                else
                    count[current.Data] = 1;

                current = current.Next;
            }

            int max = count.Values.Max();
            var modes = count.Where(x => x.Value == max).Select(x => x.Key);

            Console.WriteLine("Modas(s): " + string.Join(", ", modes));
        }

        public void ShowGraph()
        {
            if (head == null)
            {
                Console.WriteLine("Lista vacía.");
                return;
            }

            Dictionary<T, int> count = new Dictionary<T, int>();
            Node<T> current = head;

            while (current != null)
            {
                if (count.ContainsKey(current.Data))
                    count[current.Data]++;
                else
                    count[current.Data] = 1;
                current = current.Next;
            }

            foreach (var pair in count)
            {
                Console.WriteLine($"{pair.Key}: {new string('*', pair.Value)}");
            }
        }

        public bool Exists(T value)
        {
            Node<T> current = head;
            while (current != null)
            {
                if (current.Data.CompareTo(value) == 0)
                    return true;
                current = current.Next;
            }
            return false;
        }

        public void RemoveOneOccurrence(T value)
        {
            Node<T> current = head;

            while (current != null)
            {
                if (current.Data.CompareTo(value) == 0)
                {
                    if (current == head)
                        head = current.Next;
                    if (current == tail)
                        tail = current.Previous;
                    if (current.Previous != null)
                        current.Previous.Next = current.Next;
                    if (current.Next != null)
                        current.Next.Previous = current.Previous;

                    Console.WriteLine($"Se eliminó una ocurrencia de {value}");
                    return;
                }
                current = current.Next;
            }
            Console.WriteLine("No se encontró el elemento.");
        }

        public void RemoveAllOccurrences(T value)
        {
            Node<T> current = head;
            bool found = false;

            while (current != null)
            {
                if (current.Data.CompareTo(value) == 0)
                {
                    Node<T> temp = current.Next;

                    if (current == head)
                        head = current.Next;
                    if (current == tail)
                        tail = current.Previous;
                    if (current.Previous != null)
                        current.Previous.Next = current.Next;
                    if (current.Next != null)
                        current.Next.Previous = current.Previous;

                    current = temp;
                    found = true;
                }
                else
                {
                    current = current.Next;
                }
            }

            if (found)
                Console.WriteLine($"Se eliminaron todas las ocurrencias de {value}");
            else
                Console.WriteLine("No se encontró el elemento.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DoublyLinkedList<string> list = new DoublyLinkedList<string>();
            int option;
            do
            {
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Adicionar");
                Console.WriteLine("2. Mostrar hacia adelante");
                Console.WriteLine("3. Mostrar hacia atrás");
                Console.WriteLine("4. Ordenar descendentemente");
                Console.WriteLine("5. Mostrar moda(s)");
                Console.WriteLine("6. Mostrar gráfico");
                Console.WriteLine("7. Existe");
                Console.WriteLine("8. Eliminar una ocurrencia");
                Console.WriteLine("9. Eliminar todas las ocurrencias");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");
                option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        Console.Write("Ingrese elemento: ");
                        string data = Console.ReadLine();
                        list.AddOrdered(data);
                        break;
                    case 2:
                        list.ShowForward();
                        break;
                    case 3:
                        list.ShowBackward();
                        break;
                    case 4:
                        list.SortDescending();
                        Console.WriteLine("Lista ordenada descendentemente.");
                        break;
                    case 5:
                        list.ShowModes();
                        break;
                    case 6:
                        list.ShowGraph();
                        break;
                    case 7:
                        Console.Write("Ingrese elemento a buscar: ");
                        string val = Console.ReadLine();
                        Console.WriteLine(list.Exists(val) ? "Existe" : "No existe");
                        break;
                    case 8:
                        Console.Write("Ingrese elemento a eliminar: ");
                        string r1 = Console.ReadLine();
                        list.RemoveOneOccurrence(r1);
                        break;
                    case 9:
                        Console.Write("Ingrese elemento a eliminar: ");
                        string r2 = Console.ReadLine();
                        list.RemoveAllOccurrences(r2);
                        break;
                }
            } while (option != 0);
        }
    }
}
