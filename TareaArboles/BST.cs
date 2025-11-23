using System;

namespace SolucionArboles
{
    // Clase para el nodo
    public class Nodo<T>
    {
        public int Key;       // La clave numérica
        public T Value;       // El dato guardado
        public Nodo<T> Left;
        public Nodo<T> Right;

        public Nodo(int key, T value)
        {
            Key = key;
            Value = value;
            Left = null;
            Right = null;
        }
    }

    // Clase principal del Árbol
    public class BST<T>
    {
        public Nodo<T> Root;

        public BST()
        {
            Root = null;
        }

        // --- 1. INSERTAR (Actualiza si la clave ya existe) ---
        public void Insertar(int key, T value)
        {
            Root = InsertarRec(Root, key, value);
        }

        private Nodo<T> InsertarRec(Nodo<T> root, int key, T value)
        {
            if (root == null) return new Nodo<T>(key, value);

            if (key < root.Key)
                root.Left = InsertarRec(root.Left, key, value);
            else if (key > root.Key)
                root.Right = InsertarRec(root.Right, key, value);
            else
            {
                // Si la clave es igual, actualizamos el valor (Requisito problemas 1 y 4)
                root.Value = value;
            }
            return root;
        }

        // --- 2. BUSCAR ---
        public Nodo<T> Buscar(int key)
        {
            return BuscarRec(Root, key);
        }

        private Nodo<T> BuscarRec(Nodo<T> root, int key)
        {
            if (root == null || root.Key == key) return root;

            if (key < root.Key) return BuscarRec(root.Left, key);
            else return BuscarRec(root.Right, key);
        }

        // Método especial para mostrar el camino (Problema 3 y 8)
        public void BuscarConTraza(int key)
        {
            Nodo<T> actual = Root;
            Console.Write($"Buscando {key}: Raíz");

            while (actual != null)
            {
                if (key == actual.Key)
                {
                    Console.WriteLine($" -> Encontrado en {actual.Key}!");
                    return;
                }
                else if (key < actual.Key)
                {
                    Console.Write($" -> Izq({actual.Key})");
                    actual = actual.Left;
                }
                else
                {
                    Console.Write($" -> Der({actual.Key})");
                    actual = actual.Right;
                }
            }
            Console.WriteLine(" -> NULL (No existe)");
        }

        // --- 3. ELIMINAR ---
        public void Eliminar(int key)
        {
            Root = EliminarRec(Root, key);
        }

        private Nodo<T> EliminarRec(Nodo<T> root, int key)
        {
            if (root == null) return root;

            if (key < root.Key)
                root.Left = EliminarRec(root.Left, key);
            else if (key > root.Key)
                root.Right = EliminarRec(root.Right, key);
            else
            {
                // Caso 1: Sin hijos o Caso 2: Un solo hijo
                if (root.Left == null) return root.Right;
                if (root.Right == null) return root.Left;

                // Caso 3: Dos hijos. Buscar sucesor (menor de la derecha)
                Nodo<T> sucesor = ObtenerMinimo(root.Right);

                // Copiar datos del sucesor
                root.Key = sucesor.Key;
                root.Value = sucesor.Value;

                // Eliminar el sucesor original
                root.Right = EliminarRec(root.Right, sucesor.Key);
            }
            return root;
        }

        public Nodo<T> ObtenerMinimo(Nodo<T> root)
        {
            Nodo<T> actual = root;
            while (actual.Left != null) actual = actual.Left;
            return actual;
        }

        public Nodo<T> ObtenerMaximo(Nodo<T> root)
        {
            Nodo<T> actual = root;
            while (actual.Right != null) actual = actual.Right;
            return actual;
        }

        // --- 4. RECORRIDOS ---
        public void InOrden(Nodo<T> root)
        {
            if (root != null)
            {
                InOrden(root.Left);
                Console.Write(root.Key + " ");
                InOrden(root.Right);
            }
        }

        public void PreOrden(Nodo<T> root)
        {
            if (root != null)
            {
                Console.Write(root.Key + " ");
                PreOrden(root.Left);
                PreOrden(root.Right);
            }
        }

        public void PostOrden(Nodo<T> root)
        {
            if (root != null)
            {
                PostOrden(root.Left);
                PostOrden(root.Right);
                Console.Write(root.Key + " ");
            }
        }

        // --- 5. ALTURA ---
        public int ObtenerAltura(Nodo<T> node)
        {
            if (node == null) return 0;
            return 1 + Math.Max(ObtenerAltura(node.Left), ObtenerAltura(node.Right));
        }
    }
}