namespace App
{
    public enum Color
    {
        BLACK,
        RED
    }

    public class Node
    {
        public Node parent, left, right;
        public Color color;
        public int id;
        public string name, surname;
        public int birthyear;

        public Node(int id)
        {
            this.id = id;
            color = Color.RED;
            parent = null;
            left = null;
            right = null;
            name = "";
            surname = "";
            birthyear = 0;
        }

        public Node(int id, string name, string surname, int birthyear)
        {
            this.id = id;
            color = Color.RED;
            parent = null;
            left = null;
            right = null;
            this.name = name;
            this.surname = surname;
            this.birthyear = birthyear;
        }
    }
}
