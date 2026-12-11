using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NEA.Models.LinkedLists
{
    // Used as a replacement to the pre-built list system - cuts down the scale of functionality of traditional  system into what my program actually needs
    public class CustomLinkedList<T>
    {
        private Node<T> head; // The starting entry point of the list

        // Constrcutor
        public CustomLinkedList(params T[] values)
        {
            head = null;

            // Alows elements of lists to be set directly from constructor
            foreach (T value in values)
            {
                Append(value);
            }
        }

        // Add a node to the very end of the list
        public void Append(T data)
        {
            Node<T> newNode = new Node<T>(data);

            // If the list is empty, make this the head
            if (head == null)
            {
                head = newNode;
                return;
            }

            // Otherwise, traverse to the end of the list
            Node<T> current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }

            // Link the last node to our new node
            current.Next = newNode;
        }


        // Add a node to the very front of the list
        public void Prepend(T data)
        {
            Node<T> newNode = new Node<T>(data);
            // Point new node to the old head

            newNode.Next = head;

            // Move head to point to the new node
            head = newNode;      
        }

        // Returns the data at a specific index 
        public T GetAt(int index)
        {
            // Case 1: index is negative
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index cannot be negative.");
            }

            Node<T> current = head;
            int counter = 0;

            // Step through the chain until we reach the index or the tail of the list
            while (current != null)
            {
                if (counter == index)
                {
                    // Data found
                    return current.Data; 
                }

                // Move to the next node
                current = current.Next; 
                counter++;
            }

            // Case 2: index is larger than the number of nodes in the list
            throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range of the list.");
        }

        // Remove element from list
        public bool Remove(T value)
        {
            Node<T> current = head;
            Node<T> previous = null;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, value))
                {
                    if (previous == null)
                        head = current.Next;
                    else
                        previous.Next = current.Next;

                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }

        // Returns length of the linked list - number of elements
        public int GetLength()
        {
            Node<T> current = head;
            int counter = 0;

            while (current != null)
            {
                // Move to the next node
                current = current.Next; 
                counter++;
            }

            return counter;
        }

        // Converts list to array format
        public T[] ToArray()
        {
            Node<T> current = head;

            // Serves as index position for array
            int counter = 0;

            // Initialise static array
            T[] linkedListArray = new T[GetLength()];

            while (current != null)
            {
                // Make array arrange elements 
                linkedListArray[counter] = current.Data;

                // Move to the next node
                current = current.Next; 

                counter++;
            }
            return linkedListArray; 
        }

        // Checks if data item exists in list
        public bool Find(T value)
        {
            Node<T> current = head;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, value))
                {
                    // Data was found
                    return true;
                }

                // Move to the next node
                current = current.Next;
            }

            // Data not found
            return false;
        }

        // Print the full list layout - used for debugging purposes
        public void PrintList()
        {
            Node<T> current = head;

            // Print out each element individually
            while (current != null)
            {
                Console.Write(current.Data + " -> ");
                current = current.Next;
            }

            Console.WriteLine("null");
        }
    }
}
