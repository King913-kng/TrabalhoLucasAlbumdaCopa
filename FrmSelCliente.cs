<<<<<<< Updated upstream
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Trabalho_Crud_Album_da_Copa
{
    public partial class FrmSelCliente : Form
    {
        //Variaveis globais para arrays ([]), ex: string[], utilizar (_) para indicação de variavel global
        string[] _arquivos;

        List<string[]> _lista = new List<string[]>();

        private Image imgCheck;
        private Image imgUncheck;
        private Image imgHeart;
        private Image imgHeartEmpty;
        private Image imgTrash;
        private Image imgEye;


        public FrmSelCliente()
        {
            InitializeComponent();
            //Carregar os arquivos juntos com a abertura da tela

            CarregarCadastros(TXTBNomePesq.Text);
            CarregarImagens();

        }

        void CarregarImagens()
        {
            try
            {
                // Cria o caminho dinâmico apontando para uma pasta chamada "imagens" 
                // que deve ficar junto do arquivo .exe do seu programa
                string pastaIcons = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imagens");

                if (!Directory.Exists(pastaIcons))
                {
                    Directory.CreateDirectory(pastaIcons);
                }

                // Carrega cada imagem combinando a pasta com o nome do arquivo
                imgCheck = Image.FromFile(Path.Combine(pastaIcons, "Check.png"));
                imgUncheck = Image.FromFile(Path.Combine(pastaIcons, "Uncheck.png"));
                imgHeart = Image.FromFile(Path.Combine(pastaIcons, "Heart.png"));
                imgHeartEmpty = Image.FromFile(Path.Combine(pastaIcons, "Unheart.png"));
                imgTrash = Image.FromFile(Path.Combine(pastaIcons, "Trash.png"));
                imgEye = Image.FromFile(Path.Combine(pastaIcons, "Eye.png"));
            }
            catch (Exception ex)
            {
                // Se a pasta ou as imagens não estiverem no local correto, o sistema avisa sem travar
                MessageBox.Show("Erro ao carregar imagens do sistema.\nCertifique-se de que a pasta 'imagens' existe junto ao executável.\n\nDetalhes: " + ex.Message);
            }
        }

        void CarregarArquivos()
        {
            string caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "principal");


            try
            {
                _arquivos = Directory.GetFiles(caminho, "*.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar arquivos: " + ex.Message);
            }

        }

        void CarregarConteudo()
        {
            //Verificar se existe algum diretorio no array

            if(_arquivos == null || _arquivos.Length == 0)
            {
                MessageBox.Show("Nenhum arquivo encontrado.");
                return; //parou a execução

            }

            string[] conteudo;

            //Limpar a lista de cadastro
            _lista.Clear();

            try
            {

                for (int i = 0; i < _arquivos.Length; i++)
                {
                    conteudo = File.ReadAllLines(_arquivos[i]);

                    for (int j = 0; j < conteudo.Length; j++)
                    {

                        string[] linha = conteudo[j].Split('|');

                        //array temporario para leitura
                        string[] registro = new string[8];

                        registro[0] = _arquivos[i];

                        //Cada linha aqui é um campo diferente, ja utilizando metodo replace para remover
                        //o nome do campo populando o array apenas com a informação

                        registro[1] = linha[0];//nome
                        registro[2] = linha[1];//tipo
                        registro[3] = linha[2];//seleção
                        registro[4] = linha[3];//tipo da figurinha Comum/Especial
                        registro[5] = linha[4];//Status: Obtida
                        registro[6] = linha[5];//Status: Desejada
                        registro[7] = linha[6];//Posição da imagem

                        //Agora temos um registro com todas informações do arquivo
                        //Adicionaremos o registro na lista
                        //Cada item da lista sera um array, onde cada array tera as informações do arquivo

                        _lista.Add(registro);



                    }
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar conteudo: " + ex.Message);
            }

        }

        //Metodo de filtro
        //pegaremos a posição do array referente a informação filtrada

        void FiltrarLista(string filtro)
        {
            if(string.IsNullOrEmpty(filtro))
            {
                return;
            }

            List<string[]> listaFiltrada = new List<string[]>();

            //Loop para percorrer a lista original

            for (int i = 0; i < _lista.Count; i++)
            {
                //comparação do conteudo nome do registro

                string[] item = _lista[i];

                if (item[1].Contains(filtro))
                {
                    listaFiltrada.Add(item);
                }

            }

            _lista.Clear();

            _lista = listaFiltrada;
        }

        void CarregarListBox()
        {
            lsbRegistros.Items.Clear();

            for(int i = 0; i < _lista.Count; i++)
            {
                //Para colocar os dados na list box, acessaremos o campo do registro, utilizando a posição do item na lista
                //e a posição do campo no array

                string[] item = _lista[i];

                lsbRegistros.Items.Add(item[1]);

            }
        }

        void CarregarIcons()
        {
            string[] registro = GetRegistro();
            if (registro == null)
                return;

            if (registro.Length < 8)
            {
                MessageBox.Show("Registro inválido.");
                return;
            }

            string obtidaStr = registro[5];
            string desejadaStr = registro[6];

            if (obtidaStr == "False")
            {
                //Se a figurinha não for obtida, exibe o check vermelho
                PXBCheck.Image = imgUncheck;
            }
            else
            {
                //Se a figurinha for obtida, exibe o check verde
                PXBCheck.Image = imgCheck;
            }

            if (obtidaStr == "False")
            {
                //Se a figurinha não for desejada, exibe o coração vazio
                PBDesj.Image = imgHeartEmpty;
            }
            
            else
            {
                //Se a figurinha for desejada, exibe o coração cheio
                PBDesj.Image = imgHeart;
            }

                // Garante que as imagens foram carregadas
                if (imgCheck == null || imgUncheck == null || imgHeart == null || imgHeartEmpty == null)
            {
                CarregarImagens();
            }

            // Atualiza tooltip se existir
            if (_toolTip != null)
            {
                _toolTip.SetToolTip(PXBCheck, obtida ? "Obtida — clique para marcar como não obtida" : "Não obtida — clique para marcar como obtida");
                _toolTip.SetToolTip(PBDesj, desejada ? "Na lista de desejos — clique para remover" : "Não está na lista — clique para adicionar");
            }
        }

        void CarregarCadastros(string filtro)
        {
            CarregarArquivos();

            CarregarConteudo();

            FiltrarLista(filtro);

            CarregarListBox();

        }

        //Function extrair registros da listbox

        string[] GetRegistro()
        {

            //Verificação dos registro selecionados
            //ListBox posição zero (0), se não houver registro selecionado, o retorno é -1

            if (lsbRegistros.SelectedIndex == -1)
            {
                MessageBox.Show("Nenhum registro selecionado");
                return null;
            }

            int id = lsbRegistros.SelectedIndex;

            return _lista[id];

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmSelCliente_Load(object sender, EventArgs e)
        {

        }

        private void BTNExcluir_Click(object sender, EventArgs e)
        {
            DialogResult retorno =
                MessageBox.Show("Deseja realmente excluir o registro?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (retorno == DialogResult.No)
                return;

            string[] registro = GetRegistro();

            if (registro == null)
                return;

            try
            {
                File.Delete(registro[0]);

                CarregarCadastros(TXTBNomePesq.Text);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Falha ao excluir o registro." + ex.Message);
            }

        }

        private void BTNVisualizar_Click(object sender, EventArgs e)
        {
            string[] registro = GetRegistro();

            if (registro == null) 
                return;

            TXTNomeV.Text = registro[1];
            TXTBJEE.Text = registro[2];
            TXTBSelList.Text = registro[3];
            TXTBCE.Text = registro[4];
            PXfig.ImageLocation = registro[7];
            CarregarIcons();



            // registro[1] = linha[0];//nome
            // registro[2] = linha[1];//tipo
            //registro[3] = linha[2];//seleção
            // registro[4] = linha[3];//tipo da figurinha Comum/Especial
            //registro[5] = linha[4];//Status: Obtida
            //registro[6] = linha[5];//Status: Desejada
            // registro[7] = linha[6];//Posição da imagem

        }

        private void BTNPesq_Click(object sender, EventArgs e)
        {

            CarregarCadastros(TXTBNomePesq.Text);

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
=======
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Trabalho_Crud_Album_da_Copa
{
    public partial class FrmSelCliente : Form
    {
        //Variaveis globais para arrays ([]), ex: string[], utilizar (_) para indicação de variavel global
        string[] _arquivos;

        List<string[]> _lista = new List<string[]>();

        private Image imgCheck;
        private Image imgUncheck;
        private Image imgHeart;
        private Image imgHeartEmpty;
        private Image imgTrash;
        private Image imgEye;


        public FrmSelCliente()
        {
            InitializeComponent();
            //Carregar os arquivos juntos com a abertura da tela

            CarregarCadastros(TXTBNomePesq.Text);
            CarregarImagens();

        }

        void CarregarImagens()
        {
            try
            {
                // Cria o caminho dinâmico apontando para uma pasta chamada "imagens" 
                // que deve ficar junto do arquivo .exe do seu programa
                string pastaIcons = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imagens");

                if (!Directory.Exists(pastaIcons))
                {
                    Directory.CreateDirectory(pastaIcons);
                }

                // Carrega cada imagem combinando a pasta com o nome do arquivo
                imgCheck = Image.FromFile(Path.Combine(pastaIcons, "Check.png"));
                imgUncheck = Image.FromFile(Path.Combine(pastaIcons, "Uncheck.png"));
                imgHeart = Image.FromFile(Path.Combine(pastaIcons, "Heart.png"));
                imgHeartEmpty = Image.FromFile(Path.Combine(pastaIcons, "Unheart.png"));
                imgTrash = Image.FromFile(Path.Combine(pastaIcons, "Trash.png"));
                imgEye = Image.FromFile(Path.Combine(pastaIcons, "Eye.png"));
            }
            catch (Exception ex)
            {
                // Se a pasta ou as imagens não estiverem no local correto, o sistema avisa sem travar
                MessageBox.Show("Erro ao carregar imagens do sistema.\nCertifique-se de que a pasta 'imagens' existe junto ao executável.\n\nDetalhes: " + ex.Message);
            }
        }

        void CarregarArquivos()
        {
            string caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "principal");


            try
            {
                _arquivos = Directory.GetFiles(caminho, "*.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar arquivos: " + ex.Message);
            }

        }

        void CarregarConteudo()
        {
            //Verificar se existe algum diretorio no array

            if(_arquivos == null || _arquivos.Length == 0)
            {
                MessageBox.Show("Nenhum arquivo encontrado.");
                return; //parou a execução

            }

            string[] conteudo;

            //Limpar a lista de cadastro
            _lista.Clear();

            try
            {

                for (int i = 0; i < _arquivos.Length; i++)
                {
                    conteudo = File.ReadAllLines(_arquivos[i]);

                    for (int j = 0; j < conteudo.Length; j++)
                    {

                        string[] linha = conteudo[j].Split('|');

                        //array temporario para leitura
                        string[] registro = new string[8];

                        registro[0] = _arquivos[i];

                        //Cada linha aqui é um campo diferente, ja utilizando metodo replace para remover
                        //o nome do campo populando o array apenas com a informação

                        registro[1] = linha[0];//nome
                        registro[2] = linha[1];//tipo
                        registro[3] = linha[2];//seleção
                        registro[4] = linha[3];//tipo da figurinha Comum/Especial
                        registro[5] = linha[4];//Status: Obtida
                        registro[6] = linha[5];//Status: Desejada
                        registro[7] = linha[6];//Posição da imagem

                        //Agora temos um registro com todas informações do arquivo
                        //Adicionaremos o registro na lista
                        //Cada item da lista sera um array, onde cada array tera as informações do arquivo

                        _lista.Add(registro);



                    }
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar conteudo: " + ex.Message);
            }

        }

        //Metodo de filtro
        //pegaremos a posição do array referente a informação filtrada

        void FiltrarLista(string filtro)
        {
            if(string.IsNullOrEmpty(filtro))
            {
                return;
            }

            List<string[]> listaFiltrada = new List<string[]>();

            //Loop para percorrer a lista original

            for (int i = 0; i < _lista.Count; i++)
            {
                //comparação do conteudo nome do registro

                string[] item = _lista[i];

                if (item[1].Contains(filtro))
                {
                    listaFiltrada.Add(item);
                }

            }

            _lista.Clear();

            _lista = listaFiltrada;
        }

        void CarregarListBox()
        {
            lsbRegistros.Items.Clear();

            for(int i = 0; i < _lista.Count; i++)
            {
                //Para colocar os dados na list box, acessaremos o campo do registro, utilizando a posição do item na lista
                //e a posição do campo no array

                string[] item = _lista[i];

                lsbRegistros.Items.Add(item[1]);

            }
        }

        void CarregarIcons()
        {
            string[] registro = GetRegistro();
            if (registro == null)
                return;

            if (registro.Length < 8)
            {
                MessageBox.Show("Registro inválido.");
                return;
            }

            string obtidaStr = registro[5];
            string desejadaStr = registro[6];

            if (obtidaStr == "False")
            {
                //Se a figurinha não for obtida, exibe o check vermelho
                PXBCheck.Image = imgUncheck;
            }
            else
            {
                //Se a figurinha for obtida, exibe o check verde
                PXBCheck.Image = imgCheck;
            }

            if (obtidaStr == "False")
            {
                //Se a figurinha não for desejada, exibe o coração vazio
                PBDesj.Image = imgHeartEmpty;
            }
            
            else
            {
                //Se a figurinha for desejada, exibe o coração cheio
                PBDesj.Image = imgHeart;
            }

                // Garante que as imagens foram carregadas
                if (imgCheck == null || imgUncheck == null || imgHeart == null || imgHeartEmpty == null)
            {
                CarregarImagens();
            }

            // Atualiza tooltip se existir
            if (_toolTip != null)
            {
                _toolTip.SetToolTip(PXBCheck, obtida ? "Obtida — clique para marcar como não obtida" : "Não obtida — clique para marcar como obtida");
                _toolTip.SetToolTip(PBDesj, desejada ? "Na lista de desejos — clique para remover" : "Não está na lista — clique para adicionar");
            }
        }

        void CarregarCadastros(string filtro)
        {
            CarregarArquivos();

            CarregarConteudo();

            FiltrarLista(filtro);

            CarregarListBox();

        }

        //Function extrair registros da listbox

        string[] GetRegistro()
        {

            //Verificação dos registro selecionados
            //ListBox posição zero (0), se não houver registro selecionado, o retorno é -1

            if (lsbRegistros.SelectedIndex == -1)
            {
                MessageBox.Show("Nenhum registro selecionado");
                return null;
            }

            int id = lsbRegistros.SelectedIndex;

            return _lista[id];

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmSelCliente_Load(object sender, EventArgs e)
        {

        }

        private void BTNExcluir_Click(object sender, EventArgs e)
        {
            DialogResult retorno =
                MessageBox.Show("Deseja realmente excluir o registro?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (retorno == DialogResult.No)
                return;

            string[] registro = GetRegistro();

            if (registro == null)
                return;

            try
            {
                File.Delete(registro[0]);

                CarregarCadastros(TXTBNomePesq.Text);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Falha ao excluir o registro." + ex.Message);
            }

        }

        private void BTNVisualizar_Click(object sender, EventArgs e)
        {
            string[] registro = GetRegistro();

            if (registro == null) 
                return;

            TXTNomeV.Text = registro[1];
            TXTBJEE.Text = registro[2];
            TXTBSelList.Text = registro[3];
            TXTBCE.Text = registro[4];
            PXfig.ImageLocation = registro[7];
            CarregarIcons();



            // registro[1] = linha[0];//nome
            // registro[2] = linha[1];//tipo
            //registro[3] = linha[2];//seleção
            // registro[4] = linha[3];//tipo da figurinha Comum/Especial
            //registro[5] = linha[4];//Status: Obtida
            //registro[6] = linha[5];//Status: Desejada
            // registro[7] = linha[6];//Posição da imagem

        }

        private void BTNPesq_Click(object sender, EventArgs e)
        {

            CarregarCadastros(TXTBNomePesq.Text);

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
>>>>>>> Stashed changes
