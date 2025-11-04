using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System.Windows.Forms;

namespace Pruebas_de_snake
{
    public partial class formSnake : Form
    {
        public formSnake()
        {
            InitializeComponent();
        }
        int columnaSnake = 0; //Representa la columna donde se va a encontrar Snake

        int filaSnake = 0; //Representa la fila donde se va a encontrar Snake
        int columnaAnteriorSnake = 0;//Guarda la columna anterior donde estuvo la cabeza
        int filaAnteriorSnake = 0;//Gurda la fila anterior donde estuvo la cabeza
        int ejex = 0;//Representa si se está moviendo por las columnas
        int ejey = 0;//Representa si se está moviendo por las filas
        public int puntuacion = 0;//Almacenará el valor de la puntuacíon total a reflejar en lblPuntos
        int CantidadDeHuevos = 0;//Va a hacer referencia a la cantidad de huevos colocados
        int CantidadDeCuerpo = 0;//Va a hacer referencia a la cantidad de colas actual
        bool SeEstaMoviendo = false;
        int CantidadDeObstaculos = 0;//Va a hacer referencia a la cantidad de obstaculos actual
        /*Esta variable pendientes */
        Pendiente pendientes = new Pendiente();
        /* de la clase Pendiente va a almacenar la cantidad de 
         huevos que faltan por colocar, asi como la posicion de los mismos*/
        bool EstaEnJuego = false;//Esta variable será true si se está jugando
        bool SeEdito = false;//Esta variable me dice si se edito el mapa, para saber como proceder con la creacion del mismo
        Snake[,] Mapa;//Va a ser el mapa, se va a inicializar mas tarde
        Snake[,] MapaOriginal;//Esta va a ser una copia del mapa, la cual voy a usar para guardar y para reiniciar
        bool SeVaAReintentar = false;
        bool SePerdio = false;


        #region Comprobaciones
        /// <summary>
        /// Comprueba si dada una posición se puede colacar un obstaculo en ella
        /// </summary>
        /// <param name="Filas"></param>
        /// <param name="Columnas"></param>
        /// <returns></returns>
        public bool SePuedeColocarObstaculo(int Filas, int Columnas)
        {
            int[] DirecF = { -1, 0, 1, 0 };
            int[] DirecC = { 0, 1, 0, -1 };
            bool[,] DesdeDondeParte = new bool[Mapa.GetLength(0), Mapa.GetLength(1)];
            DesdeDondeParte[Filas, Columnas] = true;
            for (int i = 0; i < DirecC.Length; i++)
            {
                int ContadorSegundaCasilla = 0;
                int FilaDeLACasillaAdyacente = ReevaluarFila(Filas + DirecF[i]);
                int ColumnaDeLaCasillaAdyacente = ReevaluarColumna(Columnas + DirecC[i]);
                Snake PosMapa = Mapa[FilaDeLACasillaAdyacente, ColumnaDeLaCasillaAdyacente];
                if (PosMapa == null || PosMapa != null && PosMapa.Nombre == "Libre")
                {
                    for (int j = 0; j < DirecC.Length; j++)
                    {
                        int FilaCasillaAdyacenteALaAdyacente = ReevaluarFila(FilaDeLACasillaAdyacente + DirecF[j]);
                        int ColumnaCasillaAyacenteALaAdyacente = ReevaluarColumna(ColumnaDeLaCasillaAdyacente + DirecC[j]);
                        PosMapa = Mapa[FilaCasillaAdyacenteALaAdyacente, ColumnaCasillaAyacenteALaAdyacente];
                        if ((PosMapa == null || PosMapa != null && PosMapa.Nombre == "Libre") && !DesdeDondeParte[FilaCasillaAdyacenteALaAdyacente, ColumnaCasillaAyacenteALaAdyacente]) ContadorSegundaCasilla++;
                        if (ContadorSegundaCasilla == 2) break;
                    }
                    if (ContadorSegundaCasilla < 2) return false;
                }
            }
            Snake[,] MapaTemporal = (Snake[,])Mapa.Clone();
            MapaTemporal[Filas, Columnas] = new Snake("Mina");
            return EsMapaValido(MapaTemporal);
        }
        /// <summary>
        /// Comprueba si es posible retirar un obstáculo sin que el mapa se invalide
        /// </summary>
        /// <param name="Fila"></param>
        /// <param name="Columna"></param>
        /// <returns></returns>
        public bool SePuedeQuitarObstaculo(int Fila, int Columna)
        {
            int[] dirC = { 0, 1, 0, -1 };
            int[] dirF = { -1, 0, 1, 0 };
            int ObstaculosAlrededor = 0;
            for (int i = 0; i < dirC.Length; i++)
            {
                if (Mapa[ReevaluarFila(Fila + dirF[i]), ReevaluarColumna(Columna + dirC[i])] != null && Mapa[ReevaluarFila(Fila + dirF[i]), ReevaluarColumna(Columna + dirC[i])].Nombre == "Mina") ObstaculosAlrededor++;
                if (ObstaculosAlrededor == 3) return false;
            }
            return true;
        }
        public bool CabezaEstaEnLaMismaFila()
        {

            for (int c = 0; c < Mapa.GetLength(1); c++)
            {
                if (Mapa[filaAnteriorSnake, c].Nombre == "Cabeza") return true;
            }
            return false;
        }
        public bool CabezaEstaEnLaMismaColumna()
        {
            for (int f = 0; f < Mapa.GetLength(0); f++)
            {
                if (Mapa[f, columnaAnteriorSnake].Nombre == "Cabeza") return true;
            }
            return false;
        }
        /// <summary>
        /// Comprueba si el mapa no tiene una casilla inaccesible
        /// </summary>
        /// <param name="MapaaEvaluar"></param>
        /// <returns></returns>
        public bool EsMapaValido(Snake[,] MapaaEvaluar)
        {
            int[,] MapComprobacion = new int[MapaaEvaluar.GetLength(0), MapaaEvaluar.GetLength(1)];
            int[] dirF = { -1, 0, 1, 0 };
            int[] dirC = { 0, 1, 0, -1 };
            for (int i = 0; i < MapComprobacion.GetLength(0); i++)
            {
                for (int j = 0; j < MapComprobacion.GetLength(1); j++)
                {
                    if (MapaaEvaluar[i, j] != null && MapaaEvaluar[i, j].Nombre == "Mina") MapComprobacion[i, j] = -1;
                }
            }
            for (int i = 0; i < MapaaEvaluar.GetLength(0); i++)
            {
                bool colocado = false;
                for (int j = 0; j < MapaaEvaluar.GetLength(1); j++)
                {
                    if (MapComprobacion[i, j] == 0)
                    {
                        MapComprobacion[i, j] = 1;
                        colocado = true;
                        break;
                    }
                }
                if (colocado) break;
            }
            bool HuboCambios;
            do
            {
                HuboCambios = false;
                for (int f = 0; f < MapaaEvaluar.GetLength(0); f++)
                {
                    for (int c = 0; c < MapaaEvaluar.GetLength(1); c++)
                    {
                        if (MapComprobacion[f, c] == 1)
                        {
                            for (int d = 0; d < dirC.Length; d++)
                            {
                                int fila = ReevaluarFila(f + dirF[d]);
                                int columna = ReevaluarColumna(c + dirC[d]);
                                if (MapComprobacion[fila, columna] == 0)
                                {
                                    HuboCambios = true;
                                    MapComprobacion[fila, columna] = 1;
                                }
                            }
                        }
                    }
                }
            } while (HuboCambios);
            for (int i = 0; i < MapComprobacion.GetLength(0); i++)
            {
                for (int j = 0; j < MapComprobacion.GetLength(1); j++)
                {
                    if (MapComprobacion[i, j] == 0) return false;
                }
            }
            return true;
        }
        /// <summary>
        /// Comprueba que la cantidad de casillas disponibles sea mayor que la cantidad de huevos a colocar
        /// </summary>
        /// <returns></returns>
        public bool SeGano()
        {
            int casillasLibres = 0;
            for (int i = 0; i < Mapa.GetLength(0); i++)
            {
                for (int j = 0; j < Mapa.GetLength(1); j++)
                {
                    if (Mapa[i, j].Nombre == "Libre") casillasLibres++;
                    if (casillasLibres == (int)numhuevos.Value) return false;
                }
            }
            return true;
        }
        #endregion
        #region Lógica del juego
        public void ReiniciarValoresDeObstaculos()
        {
            CantidadDeObstaculos = 0;
            numObstaculos.Value = 1;
        }
        /// <summary>
        /// Comienza toda la lógica del juego y esconde lo innecesario y muestra la puntucion
        /// </summary> 
        private void Jugar()
        {
            DefinirMapa((int)numFilas.Value, (int)numColumnas.Value);
            ActiveControl = btnJugar;
            txboxNombreDelMapa.Visible = false;
            btnInfo.Visible = false;
            timer1.Interval = 1000 / (int)numvelocidad.Value;
            lblFilas.Visible = false;
            Save.Visible = false;
            lblObstaculos.Visible = false;
            lblColumnas.Visible = false;
            lblCantidadHuevos.Visible = false;
            numColumnas.Visible = false;
            numFilas.Visible = false;
            numhuevos.Visible = false;
            numObstaculos.Visible = false;
            btnDetener.Visible = false;
            lbltextpunt.Visible = true;
            lblPuntos.Visible = true;
            EstaEnJuego = true;
            btnLoad.Visible = false;
            lblCuadrosXS.Visible = false;
            numvelocidad.Visible = false;
            Continuar();
        }
        /// <summary>
        /// Inicia el Timer y cambia el texto del boton jugar para pausa
        /// </summary>
        private void Continuar()
        {
            timer1.Enabled = true;
            btnJugar.Text = "Pausa";
        }
        /// <summary>
        /// Detiene el juego, esconde la puntuación, y muestra los controles para editar
        /// </summary>
        private void Detener()
        {
            ReiniciarValoresDeObstaculos();
            SePerdio = false;
            txboxNombreDelMapa.Visible = true;
            btnInfo.Visible = true;
            btnLoad.Visible = true;
            SeVaAReintentar = false;
            SeEstaMoviendo = false;
            pendientes.FaltanPorColocar = 0;
            CantidadDeCuerpo = 0;
            ejex = 0;
            ejey = 0;
            puntuacion = 0;
            SeEdito = false;
            EstaEnJuego = false;
            ActiveControl = numColumnas;
            lbltextpunt.Visible = false;
            Save.Visible = true;
            lblPuntos.Visible = false;
            lblFilas.Visible = true;
            lblObstaculos.Visible = true;
            lblColumnas.Visible = true;
            lblCantidadHuevos.Visible = true;
            numColumnas.Visible = true;
            numFilas.Visible = true;
            numhuevos.Visible = true;
            numObstaculos.Visible = true;
            btnDetener.Visible = true;
            lblCuadrosXS.Visible = true;
            numvelocidad.Visible = true;
            CantidadDeHuevos = 0;
            pendientes = new Pendiente();
            btnReintentar.Visible = false;

            Pausa();
        }
        /// <summary>
        /// Detiene el Timer y cambia el texto del boton jugar por Continuar
        /// </summary>
        private void Pausa()
        {
            timer1.Enabled = false;
            btnJugar.Text = "Continuar";
        }
        /// <summary>
        /// Coloca en el mapa los huevos
        /// </summary>
        /// <param name="Mapa"></param>
        public void ColocarHuevos()
        {
            Random valorAleatorio = new Random();//declaro un nuevo objeto de tipo Random con nombre valorAleatorio
            int cantidad = (int)numhuevos.Value; //Almacena la cantidad de huevos definidos por el usuario
            #region Probando la indispensabilidad de este codigo
            //int cantidadTemporal = 0;
            //for (int i = 0; i < Mapa.GetLength(0); i++)
            //{
            //    for (int j = 0; j < Mapa.GetLength(1); j++)
            //    {
            //        if (Mapa[i, j].Nombre == "Libre") cantidadTemporal++;
            //        if (cantidadTemporal == cantidad) break;
            //    }
            //    if (cantidadTemporal == cantidad) break;
            //}
            //cantidad = cantidadTemporal;
            #endregion
            int Filas = valorAleatorio.Next(0, (int)numFilas.Value - 1);//Genera un numero aleatorio entre 0 y la cantidad de filas-1 para no salirnos de  array
            int Columnas = valorAleatorio.Next(0, (int)numColumnas.Value - 1);//Genera un numero aleatorio entre 0 y la cantidad de columnas-1 para no salirnos de  array
            while (cantidad > 0)
            {
                while (Mapa[Filas, Columnas].Nombre != "Libre")
                {
                    Filas = valorAleatorio.Next(0, (int)numFilas.Value);
                    Columnas = valorAleatorio.Next(0, (int)numColumnas.Value);
                }//Verifico que la casilla a colocar sea valida, en caso contrario reevaluo las fila y la columna

                //Coloco el huevo en la posicion valida y defino las propiedades que va a tener
                Mapa[Filas, Columnas] = new Snake("Huevos");
                Mapa[Filas, Columnas].PosicionF = Filas;
                Mapa[Filas, Columnas].PosicionC = Columnas;
                Mapa[Filas, Columnas].Cantidad = cantidad;
                Mapa[Filas, Columnas].Puntuacion = cantidad * 100;
                cantidad--;//Disminullo la cantidad de huevos por colocar
                CantidadDeHuevos++;
            }
            Tablero.Refresh();
        }
        /// <summary>
        /// Va a generar todos los obstaculos del mapa y a colocar las casillas vacias, en caso de que se editara antes, solo coloca casillas vacias y la cabeza
        /// </summary>
        /// <param name="filas"></param>
        /// <param name="columnas"></param>
        public void DefinirMapa(int filas, int columnas)
        {
            Random valorAleatorio = new Random();
            int Filas = valorAleatorio.Next(0, filas);
            int Columnas = valorAleatorio.Next(0, columnas);
            if (!SeVaAReintentar)//Con esto me aseguro de no recrear un mapa distinto
            {
                if (!SeEdito | (int)numObstaculos.Value != CantidadDeObstaculos)
                {
                    Mapa = new Snake[filas, columnas];
                    int aColocar = (int)numObstaculos.Value;
                    ColocarObstaculos(aColocar);
                }
                MapaOriginal = (Snake[,])Mapa.Clone();
            }
            if (SeVaAReintentar) Mapa = (Snake[,])MapaOriginal.Clone();//Aqui le asigno el mapa que contiene solo los obstaculos
            while (Mapa[Filas, Columnas] != null)
            {
                Filas = valorAleatorio.Next(0, (int)numFilas.Value);
                Columnas = valorAleatorio.Next(0, (int)numColumnas.Value);
            }
            filaSnake = Filas;
            columnaSnake = Columnas;
            Mapa[filaSnake, columnaSnake] = new Snake("Cabeza");
            int[] dirc = { 0, 1, 0, -1 };
            int[] dirf = { -1, 0, 1, 0 };
            int index = valorAleatorio.Next(0, 4);
            while (Mapa[ReevaluarFila(Filas + dirf[index]), ReevaluarColumna(Columnas + dirc[index])] != null)
            {
                index = valorAleatorio.Next(0, 4);
            }
            int filaCuerpo = ReevaluarFila(Filas + dirf[index]);
            int columnaCuerpo = ReevaluarColumna(Columnas + dirc[index]);
            Mapa[filaCuerpo, columnaCuerpo] = new Snake("Cuerpo");
            Mapa[filaCuerpo, columnaCuerpo].PosicionF = filaCuerpo;
            Mapa[filaCuerpo, columnaCuerpo].PosicionC = columnaCuerpo;
            CantidadDeCuerpo++;
            filaAnteriorSnake = filaCuerpo;
            columnaAnteriorSnake = columnaCuerpo;
            for (int f = 0; f < Mapa.GetLength(0); f++)
            {
                for (int c = 0; c < Mapa.GetLength(1); c++)
                {
                    if (Mapa[f, c] == null)
                        Mapa[f, c] = new Snake("Libre");
                }
            }
            ColocarHuevos();
        }
        public void Movimiento()
        {
            int filas = (int)numFilas.Value;
            int columnas = (int)numColumnas.Value;
            columnaAnteriorSnake = columnaSnake;
            filaAnteriorSnake = filaSnake;
            if (ejey == 1)
            {
                if (filaSnake - 1 < 0)
                {
                    Colicion(filas - 1, columnaSnake);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filas - 1, columnaSnake);
                        filaSnake = filas - 1;
                    }

                }
                else
                {
                    Colicion(filaSnake - 1, columnaSnake);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filaSnake - 1, columnaSnake);
                        filaSnake--;
                    }
                }
            }
            if (ejey == -1)
            {
                if (filaSnake + 1 >= filas)
                {
                    Colicion(0, columnaSnake);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, 0, columnaSnake);
                        filaSnake = 0;
                    }
                }
                else
                {
                    Colicion(filaSnake + 1, columnaSnake);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filaSnake + 1, columnaSnake);
                        filaSnake++;
                    }
                }
            }
            if (ejex == -1)
            {
                if (columnaSnake - 1 < 0)
                {
                    Colicion(filaSnake, columnas - 1);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filaSnake, columnas - 1);
                        columnaSnake = columnas - 1;
                    }
                }
                else
                {
                    Colicion(filaSnake, columnaSnake - 1);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filaSnake, columnaSnake - 1);
                        columnaSnake--;
                    }
                }
            }
            if (ejex == 1)
            {
                if (columnaSnake + 1 >= columnas)
                {
                    Colicion(filaSnake, 0);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filaSnake, 0);
                        columnaSnake = 0;
                    }
                }
                else
                {
                    Colicion(filaSnake, columnaSnake + 1);
                    if (!SePerdio)
                    {
                        Rotar(filaSnake, columnaSnake, filaSnake, columnaSnake + 1);
                        columnaSnake++;
                    }
                }
            }
        }
        /// <summary>
        /// Rota dos posiciones dadas
        /// </summary>
        /// <param name="FS"></param>
        /// <param name="CS"></param>
        /// <param name="FD"></param>
        /// <param name="CD"></param>
        /// <returns></returns>
        public void Rotar(int FS, int CS, int FD, int CD)
        {
            Snake temp = Mapa[FD, CD];
            Mapa[FD, CD] = Mapa[FS, CS];
            Mapa[FS, CS] = temp;
        }
        /// <summary>
        /// Evalua si hubo algun tipo de contacto con algún objeto
        /// </summary>
        /// <param name="FD"></param>
        /// <param name="CD"></param>
        public void Colicion(int FD, int CD)
        {
            if (Mapa[FD, CD].Nombre == "Huevos")
            {
                if (CantidadDeHuevos != 1)
                {
                    IntercambiarPuntuacionEntreHuevos(FD, CD);
                    puntuacion += Mapa[FD, CD].Puntuacion;
                }
                pendientes.FaltanPorColocar += Mapa[FD, CD].Cantidad;
                if (CantidadDeCuerpo != 0)
                {
                    pendientes.Fila = (DeterminarFilaCuerpo(CantidadDeCuerpo - 1));
                    pendientes.Columnas = (DeterminarColumnaCuerpo(CantidadDeCuerpo - 1));
                }
                else
                {
                    pendientes.Fila = FD;
                    pendientes.Columnas = CD;
                }
                Mapa[FD, CD] = new Snake("Libre");
                CantidadDeHuevos--;
            }
            else
            {
                if (Mapa[FD, CD].Nombre == "Mina" && !SePerdio)
                {
                    PBXGif.Image = Properties.Resources.quiet_anim;
                    Mapa[FD, CD] = new Snake("Exploción");
                    btnDetener.Visible = false;
                    lblPerdistes.Visible = true;
                    lblPerdistes.Text = "BOSS...BOSS.....BOOOOOOOOSS";
                    btnOtroMapa.Visible = true;
                    btnOtroMapa.Enabled = true;
                    btnReintentar.Enabled = true;
                    btnReintentar.Visible = true;
                    SeEstaMoviendo = false;
                    timer1.Enabled = false;
                    SePerdio = true;
                    Tablero.Refresh();
                }
                else
                {
                    if (Mapa[FD, CD].Nombre == "Cuerpo" && !SePerdio)
                    {
                        PBXGif.Image = Properties.Resources.quiet_anim;
                        Mapa[FD, CD] = new Snake("Exploción");
                        btnDetener.Visible = false;
                        SePerdio = true;
                        SeEstaMoviendo = false;
                        lblPerdistes.Visible = true;
                        lblPerdistes.Text = "No se tolera el fuego amigo";
                        btnOtroMapa.Visible = true;
                        btnOtroMapa.Enabled = true;
                        btnReintentar.Enabled = true;
                        btnReintentar.Visible = true;
                        timer1.Enabled = false;
                        Tablero.Refresh();

                    }
                }
            }
        }
        /// <summary>
        /// Crea una nueva cola
        /// </summary>
        /// <param name="aCrecer"></param>
        /// <param name="fila"></param>
        /// <param name="columna"></param>
        public void ColocarCola(int fila, int columna)
        {
            if (Mapa[fila, columna].Nombre == "Libre")
            {
                Mapa[fila, columna] = new Snake("Cuerpo");
                Mapa[fila, columna].Cantidad = CantidadDeCuerpo;
                if (Mapa[fila, columna].Cantidad != 0)
                {
                    Mapa[fila, columna].PosicionC = Mapa[DeterminarFilaCuerpo(Mapa[fila, columna].Cantidad - 1), DeterminarColumnaCuerpo(Mapa[fila, columna].Cantidad - 1)].PosicionAnteriorC;
                    Mapa[fila, columna].PosicionF = Mapa[DeterminarFilaCuerpo(Mapa[fila, columna].Cantidad - 1), DeterminarColumnaCuerpo(Mapa[fila, columna].Cantidad - 1)].PosicionAnteriorF;
                }
                else
                {
                    Mapa[fila, columna].PosicionC = columnaAnteriorSnake;
                    Mapa[fila, columna].PosicionF = filaAnteriorSnake;
                }
                CantidadDeCuerpo++;
                pendientes.FaltanPorColocar--;
                Tablero.Refresh();
            }
        }
        /// <summary>
        /// Coloca la cantidad de obstaculos dada
        /// </summary>
        /// <param name="aColocar"></param>
        public void ColocarObstaculos(int aColocar)
        {
            while (aColocar > 0)
            {
                Random valorAleatorio = new Random();
                int Filas = valorAleatorio.Next(0, (int)numFilas.Value);
                int Columnas = valorAleatorio.Next(0, (int)numColumnas.Value);
                while (Mapa[Filas, Columnas] != null | !SePuedeColocarObstaculo(Filas, Columnas))
                {
                    Filas = valorAleatorio.Next(0, (int)numFilas.Value);
                    Columnas = valorAleatorio.Next(0, (int)numColumnas.Value);
                }
                Mapa[Filas, Columnas] = new Snake("Mina");
                aColocar--;
                CantidadDeObstaculos++;
            }
        }
        /// <summary>
        /// Va a verificar si se puede colocar un objeto en el lugar del mapa dado
        /// </summary>
        /// <param name="Filas"></param>
        /// <param name="Columnas"></param>
        /// <returns></returns>
        /// <summary>
        /// Hace el intercambio de posiciones de las colas del cuerpo
        /// </summary>
        public void MoverCuerpo()
        {
            int Cuerpo = 0;
            bool EncontroCuerpo0 = false;
            for (int i = 0; i <= CantidadDeCuerpo; i++)
            {
                for (int f = 0; f < Mapa.GetLength(0); f++)
                {
                    for (int c = 0; c < Mapa.GetLength(1); c++)
                    {
                        Snake DiamonDog = Mapa[f, c];
                        if (DiamonDog.Nombre == "Cuerpo")
                        {
                            if (DiamonDog.Cantidad == 0 && !EncontroCuerpo0)
                            {
                                DiamonDog.PosicionAnteriorC = DiamonDog.PosicionC;
                                DiamonDog.PosicionAnteriorF = DiamonDog.PosicionF;
                                DiamonDog.PosicionC = columnaAnteriorSnake;
                                DiamonDog.PosicionF = filaAnteriorSnake;
                                EncontroCuerpo0 = true;
                                Cuerpo++;
                                Mapa[DiamonDog.PosicionF, DiamonDog.PosicionC] = DiamonDog;
                                Mapa[f, c] = new Snake("Libre");
                            }
                            else
                            {
                                if (EncontroCuerpo0 && DiamonDog.Cantidad == Cuerpo)
                                {
                                    DiamonDog.PosicionAnteriorC = DiamonDog.PosicionC;
                                    DiamonDog.PosicionAnteriorF = DiamonDog.PosicionF;
                                    int F = DeterminarFilaCuerpo(DiamonDog.Cantidad - 1);
                                    int C = DeterminarColumnaCuerpo(DiamonDog.Cantidad - 1);
                                    DiamonDog.PosicionC = Mapa[F, C].PosicionAnteriorC;
                                    DiamonDog.PosicionF = Mapa[F, C].PosicionAnteriorF;
                                    Cuerpo++;
                                    Mapa[DiamonDog.PosicionF, DiamonDog.PosicionC] = DiamonDog;
                                    Mapa[f, c] = new Snake("Libre");
                                }
                            }
                        }
                    }
                }
            }
        }//Comentar
        /// <summary>
        /// Localiza la Y de la cola que se desea
        /// </summary>
        /// <param name="cantidad"></param>
        /// <returns></returns>
        public int DeterminarFilaCuerpo(int cantidad)
        {
            for (int f = 0; f < Mapa.GetLength(0); f++)
            {
                for (int c = 0; c < Mapa.GetLength(1); c++)
                {
                    if (Mapa[f, c].Nombre == "Cuerpo" && Mapa[f, c].Cantidad == cantidad) return f;
                }
            }
            throw new Exception("Fallo al determinar la fila del Cuerpo a seguir, este error solo sale cuando pierdes");
        }//Comentar
        /// <summary>
        /// Localiza la X de la cola que se desea
        /// </summary>
        /// <param name="cantidad"></param>
        /// <returns></returns>
        public int DeterminarColumnaCuerpo(int cantidad)
        {
            for (int f = 0; f < Mapa.GetLength(0); f++)
            {
                for (int c = 0; c < Mapa.GetLength(1); c++)
                {
                    if (Mapa[f, c].Nombre == "Cuerpo" && Mapa[f, c].Cantidad == cantidad) return c;
                }
            }
            throw new Exception("Fallo al determinar la columna del Cuerpo a seguir");
        }
        /// <summary>
        /// Algoritmo de Lee circular que intercambia la puntuacion de un huevo con el mas cercano
        /// </summary>
        /// <param name="fila"></param>
        /// <param name="columna"></param>
        public void IntercambiarPuntuacionEntreHuevos(int fila, int columna)
        {
            int[,] MapaTemporal = new int[Mapa.GetLength(0), Mapa.GetLength(1)];
            for (int f = 0; f < MapaTemporal.GetLength(0); f++)
            {
                for (int c = 0; c < MapaTemporal.GetLength(1); c++)
                {
                    if (Mapa[f, c].Nombre == "Mina") MapaTemporal[f, c] = -1;
                    else
                    if (Mapa[f, c].Nombre == "Huevos") MapaTemporal[f, c] = -2;
                }
            }
            MapaTemporal[fila, columna] = 1;
            int[] DireC = { 0, 1, 0, -1 };
            int[] DireF = { -1, 0, 1, 0 };
            int Desde = 1;
            bool HuboCambios;
            bool TravesuraRealizada = false;
            Snake[] huevos = new Snake[CantidadDeHuevos - 1];
            int indexHuevos = 0;
            bool[,] PosicionesDeLosHuevos = new bool[Mapa.GetLength(0), Mapa.GetLength(1)];
            do
            {
                HuboCambios = false;
                for (int i = 0; i < MapaTemporal.GetLength(0); i++)
                {
                    for (int j = 0; j < MapaTemporal.GetLength(1); j++)
                    {
                        if (MapaTemporal[i, j] == Desde)
                        {
                            for (int d = 0; d < DireC.Length; d++)
                            {
                                int FilaDeLaCasillaSiguiente = ReevaluarFila(i + DireF[d]);
                                int ColumnaDeLaCasillaSiguiete = ReevaluarColumna(j + DireC[d]);
                                if (MapaTemporal[FilaDeLaCasillaSiguiente, ColumnaDeLaCasillaSiguiete] == -2 && !PosicionesDeLosHuevos[FilaDeLaCasillaSiguiente, ColumnaDeLaCasillaSiguiete])
                                {
                                    PosicionesDeLosHuevos[FilaDeLaCasillaSiguiente, ColumnaDeLaCasillaSiguiete] = true;
                                    huevos[indexHuevos] = Mapa[FilaDeLaCasillaSiguiente, ColumnaDeLaCasillaSiguiete];
                                    indexHuevos++;
                                    TravesuraRealizada = true;
                                }
                                else
                                {
                                    if (MapaTemporal[FilaDeLaCasillaSiguiente, ColumnaDeLaCasillaSiguiete] == 0)
                                    {
                                        MapaTemporal[FilaDeLaCasillaSiguiente, ColumnaDeLaCasillaSiguiete] = Desde + 1;
                                        HuboCambios = true;
                                    }
                                }
                            }
                        }
                    }
                }
                if (TravesuraRealizada) break;
                Desde++;
            } while (HuboCambios);
            int puntuacionDelHuevo = 0;
            for (int i = 0; i < huevos.Length; i++)
            {
                if (huevos[i] == null) break;
                if (huevos[i].Puntuacion > puntuacionDelHuevo) puntuacionDelHuevo = huevos[i].Puntuacion;
            }
            Mapa[fila, columna].Puntuacion = puntuacionDelHuevo;
        }
        #endregion
        #region Partes del Form
        private void BtnInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tu objetivo es encontrar a Quiet, ¿cómo?, recorriendo cada lugar por donde se " +
                "le dice haber visto... Pero cuidado, pueden haber obstáculos en el camino..." + '\n' + '\n' +
                "El juego consta de las reglas comunes del snake, con algunas modificaciones: " + '\n' + "1- " +
                "La puntuación la da el huevo más cercano al que te comes, pero si creces según el que te comas"
                + '\n' + "2- Quiet representa los huevos" + '\n' + "3- Las minas los obstáculos" + '\n' + "4- " +
                "VenomSnake la cabeza de la serpiente y los DiamongDogs el cuerpo" + '\n' + "5- Se gana cuando " +
                "no se puedan colocar más huevos en el mapa" + '\n' + '\n' + "***BUENA SUERTE***");
        }

        private void BtnOtroMapa_Click(object sender, EventArgs e)
        {
            ReiniciarValoresDeObstaculos();
            PBXGif.Image = null;
            Detener();
            lblPerdistes.Visible = false;
            btnReintentar.Visible = false;
            btnOtroMapa.Visible = false;
            btnOtroMapa.Enabled = false;
            btnReintentar.Enabled = false;
            btnJugar.Text = "Jugar";//Cambio el texto del boton play, reflejando jugar ya que se detuvo el juego
            btnDetener.Visible = false;
            Tablero.Refresh();
        }

        private void BtnReintentar_Click(object sender, EventArgs e)
        {
            PBXGif.Image = null;
            SeVaAReintentar = true;
            SePerdio = false;
            SeEstaMoviendo = false;
            puntuacion = 0;
            btnDetener.Visible = true;
            ActiveControl = btnJugar;
            CantidadDeHuevos = 0;
            DefinirMapa((int)numFilas.Value, (int)numColumnas.Value);
            CantidadDeCuerpo = 1;
            ejex = 0;
            ejey = 0;
            timer1.Enabled = false;
            lblPerdistes.Visible = false;
            btnReintentar.Visible = false;
            btnOtroMapa.Visible = false;
            btnOtroMapa.Enabled = false;
            pendientes = new Pendiente();
            Tablero.Refresh();
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (Mapa == null) MessageBox.Show("Debes crear el mapa");
            else
            {
                FileStream fileStream = new FileStream(txboxNombreDelMapa.Text + ".snake", FileMode.Create);
                BinaryFormatter binaryFormatter = new BinaryFormatter();

                for (int f = 0; f < Mapa.GetLength(0); f++)
                {
                    for (int c = 0; c < Mapa.GetLength(1); c++)
                    {
                        if (Mapa[f, c] == null) Mapa[f, c] = new Snake("Libre");
                    }
                }//Con esto me aseguro de que no halla ninguna casilla null, si no no se puede serializar
                binaryFormatter.Serialize(fileStream, Mapa);
                fileStream.Close();
                for (int f = 0; f < Mapa.GetLength(0); f++)
                {
                    for (int c = 0; c < Mapa.GetLength(1); c++)
                    {
                        if (Mapa[f, c].Nombre == "Libre") Mapa[f, c] = null;
                    }
                }//Con esto vuelvo al mapa a su estado original
            }

        }

        private void Load_Click(object sender, EventArgs e)
        {
            try { oFDCargarMapa.ShowDialog(); } catch { }
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    FileStream fileStream = new FileStream(oFDCargarMapa.FileName, FileMode.Open);
                    BinaryFormatter binaryFormatter = new BinaryFormatter();
                    Snake[,] MapaLeido = (Snake[,])binaryFormatter.Deserialize(fileStream);
                    Mapa = (Snake[,])MapaLeido.Clone();
                    numFilas.Value = MapaLeido.GetLength(0);
                    numColumnas.Value = MapaLeido.GetLength(1);
                    SeEdito = true;
                }
            }
            catch
            {

            }
            try
            {
                for (int f = 0; f < Mapa.GetLength(0); f++)
                    for (int c = 0; c < Mapa.GetLength(1); c++)
                        if (Mapa[f, c].Nombre != "Mina") Mapa[f, c] = null;
                int obstaculos = 0;
                for (int f = 0; f < Mapa.GetLength(0); f++)
                {
                    for (int c = 0; c < Mapa.GetLength(1); c++)
                    {
                        if (Mapa[f, c] != null && Mapa[f, c].Nombre == "Mina") obstaculos++;
                    }
                }
                numObstaculos.Value = CantidadDeObstaculos = obstaculos;
                Tablero.Refresh();
            }
            catch { MessageBox.Show("No se pudo cargar el mapa o esta dañado"); }
        }

        private void Tablero_Resize(object sender, EventArgs e)
        {
            Tablero.Refresh();
        }
        private void NumObstaculos_ValueChanged(object sender, EventArgs e)
        {
            if (!SeEdito) CantidadDeObstaculos = (int)numObstaculos.Value;
            ReevaluarCantidadDeObstaculos();

        }
        private void Numhuevos_ValueChanged(object sender, EventArgs e)
        {
            ReevaluarCantidadDeHuevos();
        }
        private void Detener_Click(object sender, EventArgs e)
        {
            Detener();
            btnJugar.Text = "Jugar";//Cambio el texto del boton play, reflejando jugar ya que se detuvo el juego
            btnDetener.Visible = false;
            Tablero.Invalidate();
        }
        private void Jugar_Click(object sender, EventArgs e)
        {
            if (btnJugar.Text == "Jugar") /*Si el usuario hace click en el boton jugar y este refleja jugar se inicia el juego*/
                Jugar();
            else //Si refleja pausa, pues se pausa el juego
            if (btnJugar.Text == "Pausa") Pausa();
            else//Se llega aqui solo si el boton refleja continuar
                Continuar();
            btnDetener.Visible = true;
            btnDetener.Text = "Parar";
        }
        private void Jugar_KeyDown(object sender, KeyEventArgs e)
        {
            Keys tecla = e.KeyCode;
            if (EstaEnJuego)
            {
                switch (tecla)
                {
                    case Keys.Up:
                        if (ejey != -1 && (!SeEstaMoviendo && Mapa[ReevaluarFila(filaSnake - 1), columnaSnake].Nombre != "Cuerpo") || !CabezaEstaEnLaMismaColumna())
                        {
                            ejey = 1;
                            ejex = 0;
                        }
                        break;
                    case Keys.Down:
                        if (ejey != 1 && (!SeEstaMoviendo && Mapa[ReevaluarFila(filaSnake + 1), columnaSnake].Nombre != "Cuerpo") || !CabezaEstaEnLaMismaColumna())
                        {
                            ejey = -1;
                            ejex = 0;
                        }
                        break;
                    case Keys.Left:
                        if (ejex != 1 && (!SeEstaMoviendo && Mapa[filaSnake, ReevaluarColumna(columnaSnake - 1)].Nombre != "Cuerpo") || !CabezaEstaEnLaMismaFila())
                        {
                            ejex = -1;
                            ejey = 0;
                        }
                        break;
                    case Keys.Right:
                        if (ejex != -1 && (!SeEstaMoviendo && Mapa[filaSnake, ReevaluarColumna(columnaSnake + 1)].Nombre != "Cuerpo") || !CabezaEstaEnLaMismaFila())
                        {
                            ejex = 1;
                            ejey = 0;
                        }
                        break;
                }
            }
            if (ejex != 0 | ejey != 0)
            {
                SeEstaMoviendo = true;
                timer1.Enabled = true;
            }
        }//PERFECCIONAR
        private void Jugar_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = true;
        }
        /// <summary>
        /// Este es el metodo referente al Timer, el cual ejecuta el movimiento tras un tiempo n
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Timer1_Tick(object sender, EventArgs e)
        {
            bool Victoria = false;
            if (CantidadDeHuevos == 0)
            {
                Victoria = SeGano();
                if (Victoria)
                {
                    PBXGif.Image = Properties.Resources.big_boss;
                    btnDetener.Visible = false;
                    lblPerdistes.Visible = true;
                    lblPerdistes.Text = "Misión cumplida BOSS";
                    btnOtroMapa.Visible = true;
                    btnOtroMapa.Enabled = true;
                    btnReintentar.Enabled = true;
                    btnReintentar.Visible = true;
                    SeEstaMoviendo = false;
                    timer1.Enabled = false;
                    SePerdio = false;
                    Tablero.Refresh();
                }
                else
                {
                    ColocarHuevos();
                    //CantidadDeHuevos = (int)numhuevos.Value;
                }
            }//Siempre que la cantidad de huevos llegue a cero, los vuelvo a colocar
            if (SeEstaMoviendo && !SePerdio && !Victoria)
            {
                Movimiento();
                if (!SePerdio && !Victoria)
                {
                    MoverCuerpo();
                    if (pendientes.FaltanPorColocar > 0)
                    {
                        ColocarCola(pendientes.Fila, pendientes.Columnas);
                    }//Con esta condicion uso la variable pendiente para ver si faltan colas por colocar
                }
            }
            if (!SePerdio && !Victoria) lblPuntos.Text = puntuacion.ToString();
            Tablero.Refresh();
        }
        private void Tablero_MouseClick(object sender, MouseEventArgs e)
        {
            if (!EstaEnJuego)//Con esta condicion evito que se edite el juego mientras se juega
            {
                int FilasM = (e.Y * (int)numFilas.Value) / Tablero.Height;//FilasM guarda la posicion Y del mause cuando se da click
                int ColumnasM = (e.X * (int)numColumnas.Value) / Tablero.Width;//FilasM guarda la posicion X del mause cuando se da click
                /*Aqui se inicializa el mapa en caso de que no se halla editado*/
                if (!SeEdito) Mapa = new Snake[(int)numFilas.Value, (int)numColumnas.Value];
                /* o sea, la primera edicion que se hace inicializa el mapa*/
                Edicion(FilasM, ColumnasM);//Mediante este metodo realizo la edicion del mapa
                Tablero.Refresh();//Hago que el usuario vea lo que coloco

            }
        }
        /// <summary>
        /// Redibuja el tablero con la nueva cantidad de columnas
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void NumColumnas_ValueChanged(object sender, EventArgs e)
        {
            if (SeEdito) Mapa = new Snake[(int)numFilas.Value, (int)numColumnas.Value];
            //Reinicio el mapa cuando se cambia el valor de la fila o la columna si se editó para estar de acorde con el nuevo mapa
            ReiniciarValoresDeObstaculos();
            ReevaluarCantidadDeHuevos();
            SeEdito = false;
            Tablero.Refresh();
        }
        private void Tablero_Paint(object sender, PaintEventArgs e)
        {
            int columnas = (int)numColumnas.Value; //Cantidad de columnas del tablero
            int filas = (int)numFilas.Value;//Cantidad de filas del tablero
            Graphics grap = e.Graphics;//Esta variable va a representar los gráficos del picture box
            float anchoCeldas = (Tablero.Width - 1f) / columnas;//Ancho que tendran las columnas
            float alturaCeldas = (Tablero.Height - 1f) / filas;//Altura que tendran las columnas
            if (!EstaEnJuego)
            {
                for (int i = 0; i <= filas; i++)//En este for se recorre todas las filas para dibujar la altura de las celdas
                {
                    grap.DrawLine(Pens.Black, 0f, alturaCeldas * i, Tablero.Width, alturaCeldas * i);
                }
                for (int i = 0; i <= columnas; i++)//En este for se recorre todas las columnas para dibujar el ancho de las celdas
                {
                    grap.DrawLine(Pens.Black, anchoCeldas * i, 0f, anchoCeldas * i, Tablero.Height);
                }
            }
            if (EstaEnJuego | SeEdito)//Con esto pinto siempre que esté en juego, o se hala editado, así evito recorridos innecesarios por la matriz
            {
                //Recorro la matriz y hago un llamado al metodo pintar segun el objeto que encuentre distindo de vacio
                if (SeEdito && !EstaEnJuego)
                {
                    for (int f = 0; f < Mapa.GetLength(0); f++)
                    {
                        for (int c = 0; c < Mapa.GetLength(1); c++)
                        {
                            if (Mapa[f, c] != null)
                                DibujarSnake(grap, (c * anchoCeldas), (f * alturaCeldas), alturaCeldas, anchoCeldas, Mapa[f, c]);
                        }
                    }
                }
                else
                {
                    for (int f = 0; f < Mapa.GetLength(0); f++)
                    {
                        for (int c = 0; c < Mapa.GetLength(1); c++)
                        {
                            if (Mapa[f, c].Nombre != "Libre")
                                DibujarSnake(grap, (c * anchoCeldas), (f * alturaCeldas), alturaCeldas, anchoCeldas, Mapa[f, c]);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Redibuja el tablero con la nueva cantidad de filas
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NumFilas_ValueChanged(object sender, EventArgs e)
        {
            if (SeEdito) Mapa = new Snake[(int)numFilas.Value, (int)numColumnas.Value];
            //Reinicio el mapa cuando se cambia el valor de la fila o la columna si se editó para estar de acorde con el nuevo mapa
            ReiniciarValoresDeObstaculos();
            ReevaluarCantidadDeHuevos();
            SeEdito = false;
            Tablero.Refresh();

        }
        /// <summary>
        /// Coloca un obstaculo en caso de ser valido, o lo quita en caso de que halla uno en la posicion
        /// </summary>
        /// <param name="fila"></param>
        /// <param name="columna"></param>
        public void Edicion(int fila, int columna)
        {
            /*Siempre que la posicion este vacia y sea valida*/
            if (Mapa[fila, columna] == null && SePuedeColocarObstaculo(fila, columna))
            {
                Mapa[fila, columna] = new Snake("Mina");
                CantidadDeObstaculos++;
            }
            else if (Mapa[fila, columna] != null && SePuedeQuitarObstaculo(fila, columna))
            {
                Mapa[fila, columna] = null;
                CantidadDeObstaculos--;
            }
            SeEdito = true;//Va a ser true ya que voy a considerar cualquier accion que haga el usuario con el mapa como edicion
            numObstaculos.Value = CantidadDeObstaculos;
            ReevaluarCantidadDeObstaculos();
        }
        /// <summary>
        /// Dibuja la imagen de Snake en las posiciones y tamaño dados
        /// </summary>
        /// <param name="gr"></param>
        /// El grafico
        /// <param name="x"></param>
        /// Punto x
        /// <param name="y"></param>
        /// Punto y
        /// <param name="altura"></param>
        /// La altura de la imagen
        /// <param name="ancho"></param>
        /// El ancho de la imagen
        private void DibujarSnake(Graphics gr, float x, float y, float altura, float ancho, Snake aPintar)
        {
            if (aPintar.Nombre == "Cabeza")
            {
                gr.DrawImage(Pruebas_de_snake.Properties.Resources.snake, x, y, ancho, altura);
            }//Venom Snake es la cabeza
            else
            {
                if (aPintar.Nombre == "Cuerpo")
                {
                    gr.DrawImage(Pruebas_de_snake.Properties.Resources.DD, x, y, ancho, altura);

                }//Cuerpo es el cuerpo
                else
                {
                    if (aPintar.Nombre == "Huevos")
                    {
                        gr.DrawImage(Pruebas_de_snake.Properties.Resources.quiet, x, y, ancho, altura);
                        RectangleF aPintarNumero = new RectangleF(x + ancho / 2, y + altura / 2, ancho, altura);
                        Font FuenteNumero = new Font(DefaultFont, FontStyle.Bold);
                        gr.DrawString("" + aPintar.Cantidad, FuenteNumero, Brushes.Black, aPintarNumero);
                        //gr.DrawEllipse(Pens.Blue, x, y, ancho, altura);


                    }//Huevos son los huevos
                    else//aPintar=Mina
                    {
                        if (aPintar.Nombre == "Mina")
                        {
                            gr.DrawImage(Pruebas_de_snake.Properties.Resources.mina1, x, y, ancho, altura);
                            //gr.DrawEllipse(Pens.Black, x, y, ancho, altura);
                        }//Mina son los obstaculos
                        else
                        {

                            if (aPintar.Nombre == "Exploción") gr.DrawImage(Pruebas_de_snake.Properties.Resources.explocion, x, y, ancho, altura);
                            //gr.DrawEllipse(Pens.Red, x, y, ancho, altura);
                        }//Va apintar la explocion
                    }
                }
            }
        }
        #endregion
        #region Reevaluaciones
        /// <summary>
        /// Garantiza que la fila no se salga del rango del mapa
        /// </summary>
        /// <param name="f"></param>
        /// <returns></returns>
        public int ReevaluarFila(int f)

        {
            if (f < 0) return Mapa.GetLength(0) - 1;
            else if (f >= Mapa.GetLength(0)) return 0;
            return f;
        }//Comentar
        /// <summary>
        /// Garantiza que la columna no se salga del rango del mapa
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public int ReevaluarColumna(int c)
        {
            if (c < 0) return Mapa.GetLength(1) - 1;
            else if (c >= Mapa.GetLength(1)) return 0;
            return c;
        }//Comentar
        public void ReevaluarCantidadDeObstaculos()
        {
            if ((int)numObstaculos.Value > ((int)numFilas.Value * (int)numColumnas.Value) / 4 && !SeEdito) numObstaculos.Value = (((int)numFilas.Value * (int)numColumnas.Value) / 4);
            ReevaluarCantidadDeHuevos();
        }
        public void ReevaluarCantidadDeHuevos()
        {
            if ((int)numhuevos.Value > (((int)numFilas.Value * (int)numColumnas.Value) - CantidadDeObstaculos) - 2)
            {
                numhuevos.Value = (((int)numFilas.Value * (int)numColumnas.Value) - CantidadDeObstaculos) - 2;
            }
        }
        #endregion
        /// <summary>
        /// Todos los objetos del juego son de tipo Snake, se daran propiedades especificas segun el string que se pase
        /// </summary>
        [Serializable]
        public class Snake
        {
            public Snake(string tipo)
            {
                Nombre = tipo;

            }
            public string Nombre { get; private set; }
            public int PosicionF { get; set; }
            public int PosicionC { get; set; }
            public int PosicionAnteriorF { get; set; }
            public int PosicionAnteriorC { get; set; }
            public int Puntuacion { get; set; }
            public int Cantidad { get; set; }


        }
         /// <summary>
         /// Clase usada para guardar una posicion o la cantidad de colas que faltan por colocar
         /// </summary>
        public class Pendiente
        {
            public Pendiente()
            {

            }
            public int FaltanPorColocar { get; set; }
            public int Fila { get; set; }
            public int Columnas { get; set; }
        }

    }
}