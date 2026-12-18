using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Kurhan.Utils {
    public class PriorityQueueTest : MonoBehaviour {

        private void Start() {
            TestInsertSort();
        }


        private void TestInsertSort() {
            // Smaller capacity to ensure it resizes up properly
            // Out of order values to ensure heap qualities. Insert order gives non-linear values of the backing array.
            // Ex: [1, 2, 3, 4, 5, 7, 8, 6, 9]
            using PriorityQueue<int> queue = new(1, Comparer<int>.Default);
            queue.Enqueue(5);
            queue.Enqueue(6);
            queue.Enqueue(7);
            queue.Enqueue(4);
            queue.Enqueue(3);
            queue.Enqueue(2);
            queue.Enqueue(8);
            queue.Enqueue(1);
            queue.Enqueue(9);

            Assert.AreEqual(9, queue.size, "Size");
            Assert.AreEqual(1, queue.Dequeue());
            Assert.AreEqual(2, queue.Dequeue());
            Assert.AreEqual(3, queue.Dequeue());
            Assert.AreEqual(4, queue.Dequeue());
            Assert.AreEqual(5, queue.Dequeue());
            Assert.AreEqual(6, queue.Dequeue());
            Assert.AreEqual(7, queue.Dequeue());
            Assert.AreEqual(8, queue.Dequeue());
            Assert.AreEqual(9, queue.Dequeue());
            Assert.AreEqual(0, queue.size, "Size");
        }

    }
}