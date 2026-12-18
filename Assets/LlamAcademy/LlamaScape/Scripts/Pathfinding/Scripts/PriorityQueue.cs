using System;
using System.Collections.Generic;
using System.Text;
using Unity.Burst;
using Unity.Collections;

namespace Kurhan.Utils {

    [BurstCompile]
    public struct PriorityQueue<T> : IDisposable where T : struct {

        public int size { get; private set; }
        public string allValues {
            get {
                if (size == 0) {
                    return "[]";
                }
                StringBuilder sb = new("[");
                for (int i = 0; i < size; ++i) {
                    sb.Append(array[i]);
                    sb.Append(", ");
                }
                sb.Append("]");
                return sb.ToString();
            }
        }

        private NativeArray<T> array;
        private IComparer<T> comparer;
        private bool isDisposed;
        private Allocator allocator;

        public PriorityQueue(int initialCapacity, IComparer<T> comparer, Allocator allocator = Allocator.Persistent) {
            array = new NativeArray<T>(initialCapacity, allocator, NativeArrayOptions.UninitializedMemory);
            size = 0;
            this.comparer = comparer;
            isDisposed = false;
            this.allocator = allocator;
        }

        public void Clear() {
            if (isDisposed) {
                throw new InvalidOperationException("Cannot Clear. Queue has been disposed.");
            }
            for(int i = 0; i < size; ++i) {
                array[i] = default; // Protect against memory leaks if T holds and reference types
            }
            size = 0;
        }

        [BurstCompile]
        public void Enqueue(T item) {
            if (isDisposed) {
                throw new InvalidOperationException("Cannot Enqueue. Queue has been disposed.");
            }
            if (array.Length <= size + 1) {
                NativeArray<T> newArray = new(array.Length * 2, allocator, NativeArrayOptions.UninitializedMemory);
                NativeArray<T>.Copy(array, newArray, array.Length);
                // This is a little weird. I'm not super stronk with multi-threaded code so I'm not sure if its needed.
                // The idea is we assign a fully initialized array to this.array before disposing the old one and losing the reference.
                NativeArray<T> oldArray = array;
                array = newArray;
                oldArray.Dispose();
            }


            int current = size;
            array[current] = item;
            size += 1;
            if (current == 0) {
                return;
            }
            int parent = GetParent(current);
            T parentValue = array[parent];
            while (comparer.Compare(parentValue, item) > 0 && current != 0) {
                array[parent] = item;
                array[current] = parentValue;

                current = parent;
                parent = GetParent(current);
                parentValue = array[parent];
            }
        }

        [BurstCompile]
        public T Dequeue() {
            if (isDisposed) {
                throw new InvalidOperationException("Cannot Dequeue. Queue has been disposed.");
            }
            if (size == 0) {
                throw new InvalidOperationException("Dequeue cannot be called now. Queue is empty.");
            }
            T result = array[0];
            size -= 1;
            if (size == 0) {
                return result;
            }
            int current = 0;
            T currentValue = array[size];
            array[0] = currentValue;

            while (true) {
                int firstChild = GetFirstChild(current);
                int secondChild = firstChild + 1;
                int smallest = current;

                if (IsValid(firstChild) && comparer.Compare(array[firstChild], array[smallest]) < 0) {
                    smallest = firstChild;
                }
                if (IsValid(secondChild) && comparer.Compare(array[secondChild], array[smallest]) < 0) {
                    smallest = secondChild;
                }
                if (smallest == current) {
                    return result;
                }
                T smallestValue = array[smallest];
                array[current] = smallestValue;
                array[smallest] = currentValue;

                current = smallest;
            }
        }

        [BurstCompile]
        private bool IsValid(int index) {
            return index < size;
        }

        [BurstCompile]
        private int GetParent(int index) {
            return (index - 1) / 2;
        }

        [BurstCompile]
        private int GetFirstChild(int index) {
            return index * 2 + 1;
        }

        public void Dispose() {
            array.Dispose();
            comparer = null;
        }

        public enum SortDirection {
            Ascending = 0,
            Descending = 1,
        }
    }
}
