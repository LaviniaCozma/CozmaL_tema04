using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Collections.Generic;
using System.Drawing;

namespace ConsoleApp3
{

    namespace ConsoleApp3
    {
        // Clasa Objectoid reprezinta un obiect 3D simplu care are o culoare, o pozitie si poate fi afectat de gravitatie
        class Objectoid
        {
            // Daca obiectul este vizibil sau nu
            private bool visibility;

            // Daca obiectul este afectat de gravitatie
            private bool isGravitiyBound;

            // Culoarea obiectului
            private Color colour;

            // Lista cu punctele (coordonatele) care formeaza obiectul
            private List<Vector3> coordList;

            // Obiect folosit pentru a genera numere aleatoare
            private Randomizer rando;

            // Cat de mult "cade" obiectul la fiecare actualizare
            private const int GRAVITY_OFFSET = 1;

            // Constructorul - se apeleaza cand se creeaza un obiect nou
            public Objectoid(bool gravity_status)
            {
                rando = new Randomizer(); // initializam generatorul de valori aleatoare

                visibility = true; // obiectul este vizibil la inceput
                isGravitiyBound = gravity_status; // salvam daca este afectat de gravitatie
                colour = rando.RandomColor(); // alegem o culoare aleatorie

                coordList = new List<Vector3>(); // lista cu coordonate

                // Generam dimensiunea si pozitia obiectului cu mici variatii
                int size_offset = rando.RandomInt(3, 7);      // cat de mare este obiectul
                int height_offset = rando.RandomInt(40, 60);  // cat de sus este plasat
                int radial_offset = rando.RandomInt(5, 15);   // cat de departe este pe axele X si Z

                // Adaugam punctele care formeaza cubul (obiectul 3D)
                coordList.Add(new Vector3(0 * size_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
                coordList.Add(new Vector3(0 * size_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
                coordList.Add(new Vector3(1 * size_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
                coordList.Add(new Vector3(1 * size_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
                coordList.Add(new Vector3(1 * size_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
                coordList.Add(new Vector3(1 * size_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
                coordList.Add(new Vector3(0 * size_offset, 1 * size_offset + height_offset, 1 * size_offset + radial_offset));
                coordList.Add(new Vector3(0 * size_offset, 1 * size_offset + height_offset, 0 * size_offset + radial_offset));
                coordList.Add(new Vector3(0 * size_offset, 0 * size_offset + height_offset, 1 * size_offset + radial_offset));
                coordList.Add(new Vector3(0 * size_offset, 0 * size_offset + height_offset, 0 * size_offset + radial_offset));
            }

            // Deseneaza obiectul pe ecran
            public void Draw()
            {
                if (visibility) // doar daca este vizibil
                {
                    GL.Color3(colour); // seteaza culoarea
                    GL.Begin(PrimitiveType.QuadStrip); // incepe desenarea
                    foreach (Vector3 v in coordList)
                    {
                        GL.Vertex3(v); // trimite fiecare punct catre OpenGL
                    }
                    GL.End(); // finalizeaza desenarea
                }
            }

            // Actualizeaza pozitia obiectului (cade in jos daca e afectat de gravitatie)
            public void UpdatePosition(bool gravity_status)
            {
                // Daca obiectul este vizibil, are gravitatie si nu a atins solul
                if (visibility && gravity_status && !GroundCollisionDetected())
                {
                    // Scade coordonata Y (inaltimea) la fiecare punct
                    for (int i = 0; i < coordList.Count; i++)
                    {
                        coordList[i] = new Vector3(coordList[i].X, coordList[i].Y - GRAVITY_OFFSET, coordList[i].Z);
                    }
                }
            }

            // Verifica daca obiectul a atins solul
            public bool GroundCollisionDetected()
            {
                foreach (Vector3 v in coordList)
                {
                    if (v.Y <= 0) // daca un punct este sub sau pe sol
                    {
                        return true; // s-a detectat coliziune
                    }
                }
                return false; // altfel, nu a atins solul
            }
        }
    }
}