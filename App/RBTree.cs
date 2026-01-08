namespace App
{
    public class RBTree
    {
        private Node root, NIL;

        public RBTree()
        {
            NIL = new Node(-1);
            NIL.color = Color.BLACK;
            root = NIL;
        }

        public (Node, int) Search(int id)
        {
            Node curr = root;
            int comparisons = 0;

            while (curr != NIL)
            {
                comparisons++;
                if (curr.id == id)
                {
                    return (curr, comparisons);
                }
                else if (id < curr.id)
                {
                    curr = curr.left;
                }
                else
                {
                    curr = curr.right;
                }
            }
            return (null, comparisons);
        }

        private void LeftRotate(Node x)
        {
            Node y = x.right;
            x.right = y.left;
            if (y.left != NIL) y.left.parent = x;
            y.parent = x.parent;
            if (x.parent == null)
            {
                root = y;
            }
            else if (x == x.parent.left)
            {
                x.parent.left = y;
            }
            else
            {
                x.parent.right = y;
            }
            y.left = x;
            x.parent = y;
        }

        private void RightRotate(Node x)
        {
            Node y = x.left;
            x.left = y.right;
            if (y.right != NIL) y.right.parent = x;
            y.parent = x.parent;
            if (x.parent == null)
            {
                root = y;
            }
            else if (x == x.parent.right)
            {
                x.parent.right = y;
            }
            else
            {
                x.parent.left = y;
            }
            y.right = x;
            x.parent = y;
        }

        public void Insert(Node N)
        {
            N.color = Color.RED;
            N.left = NIL;
            N.right = NIL;

            Node curr = root;
            Node parent = null;
            while (curr != NIL)
            {
                parent = curr;
                if (N.id < curr.id)
                {
                    curr = curr.left;
                }
                else
                {
                    curr = curr.right;
                }
            }
            N.parent = parent;

            if (parent == null)
            {
                root = N;
            }
            else if (N.id < parent.id)
            {
                parent.left = N;
            }
            else
            {
                parent.right = N;
            }

            BalanceInsert(N);
        }

        private void BalanceInsert(Node N)
        {
            // Case 1
            if (N == root)
            {
                N.color = Color.BLACK;
                return;
            }

            Node P = N.parent;
            // Case 2
            if (P.color == Color.BLACK)
            {
                return;
            }

            Node G = P.parent;
            Node U;
            if (G.left == P)
            {
                U = G.right;
            }
            else
            {
                U = G.left;
            }

            // Case 3
            if (P.color == Color.RED && U.color == Color.RED)
            {
                P.color = Color.BLACK;
                U.color = Color.BLACK;
                G.color = Color.RED;
                BalanceInsert(G);
                return;
            }

            // Case 4, 5
            if (P.color == Color.RED && U.color == Color.BLACK)
            {
                if (G.left == P)
                {
                    // Case 4
                    if (P.right == N)
                    {
                        LeftRotate(P);
                        BalanceInsert(P);
                    }
                    else // Case 5
                    {
                        RightRotate(G);
                        G.color = Color.RED;
                        P.color = Color.BLACK;
                    }
                }
                else
                {
                    // Case 4
                    if (P.left == N)
                    {
                        RightRotate(P);
                        BalanceInsert(P);
                    }
                    else // Case 5
                    {
                        LeftRotate(G);
                        G.color = Color.RED;
                        P.color = Color.BLACK;
                    }
                }
            }
        }

        public bool Remove(int id)
        {
            // Find node M
            Node M = Search(id).Item1;
            if (M == null)
            {
                return false;
            }

            // Swap M with with biggest value in it's left subtree
            if (M.left != NIL && M.right != NIL)
            {
                Node curr = M.left;

                while (curr.right != NIL)
                {
                    curr = curr.right;
                }

                M.id = curr.id;
                M = curr;
            }

            // Choose node C
            Node C;
            if (M.left != NIL)
            {
                C = M.left;
            }
            else if (M.right != NIL)
            {
                C = M.right;
            }
            else
            {
                C = M.left;
            }

            // Delete Node M
            if (M == root) // Case 1
            {
                root = C;
                C.parent = null;
            }
            else
            {
                if (M.parent.left == M)
                {
                    M.parent.left = C;
                }
                else
                {
                    M.parent.right = C;
                }
                C.parent = M.parent;
            }

            if (M.color == Color.BLACK)
            {
                if (C.color == Color.RED)
                {
                    C.color = Color.BLACK;
                }
                else
                {
                    BalanceRemove(C);
                }
            }
            return true;
        }

        private void BalanceRemove(Node N)
        {
            // Case 1
            if (N == root)
            {
                return;
            }

            Node P = N.parent;
            Node S;
            if (P.left == N) S = P.right;
            else S = P.left;
            Node SL = S.left;
            Node SR = S.right;

            // Case 2 (S - red)
            if (P.left == N)
            {
                if (S.color == Color.RED)
                {
                    P.color = Color.RED;
                    S.color = Color.BLACK;
                    LeftRotate(P);
                    BalanceRemove(N);
                    return;
                }
            }
            else
            {
                if (S.color == Color.RED)
                {
                    P.color = Color.RED;
                    S.color = Color.BLACK;
                    RightRotate(P);
                    BalanceRemove(N);
                    return;
                }
            }

            // Case 3 (S, SL, SR, P - black)
            if (S.color == Color.BLACK && P.color == Color.BLACK && SL.color == Color.BLACK && SR.color == Color.BLACK)
            {
                S.color = Color.RED;
                BalanceRemove(P);
            }

            // Case 4 (P - red, S, SL; SR - black)
            if (S.color == Color.BLACK && SL.color == Color.BLACK && SR.color == Color.BLACK && P.color == Color.RED)
            {
                P.color = Color.BLACK;
                S.color = Color.RED;
            }

            // Case 5 
            if (N == P.left)
            {
                // (S, SR - black; SL - red)
                if (S.color == Color.BLACK && SL.color == Color.RED && SR.color == Color.BLACK)
                {
                    RightRotate(S);
                    SL.color = Color.BLACK;
                    S.color = Color.RED;
                    BalanceRemove(N);
                }
            }
            else
            {
                // (S, SL - black; SR - red)
                if (S.color == Color.BLACK && SR.color == Color.RED && SL.color == Color.BLACK)
                {
                    LeftRotate(S);
                    SR.color = Color.BLACK;
                    S.color = Color.RED;
                    BalanceRemove(N);
                }
            }

            // Case 6
            if (N == P.left)
            {
                // (S - black; SR - red)
                if (S.color == Color.BLACK && SR.color == Color.RED)
                {
                    LeftRotate(P);
                    S.color = P.color;
                    P.color = Color.BLACK;
                    SR.color = Color.BLACK;
                }
            }
            else
            {
                // (S - black; SL - red)
                if (S.color == Color.BLACK && SL.color == Color.RED)
                {
                    RightRotate(P);
                    S.color = P.color;
                    P.color = Color.BLACK;
                    SL.color = Color.BLACK;
                }
            }
        }

        public Node[] Traverse()
        {
            List<Node> data = new List<Node>();
            TraverseHelper(ref data, root);
            return data.ToArray();
        }

        private void TraverseHelper(ref List<Node> data, Node curr)
        {
            if (curr != NIL)
            {
                TraverseHelper(ref data, curr.left);
                data.Add(curr);
                TraverseHelper(ref data, curr.right);
            }
        }
    }
}
