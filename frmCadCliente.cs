<<<<<<< Updated upstream
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Trabalho_Crud_Album_da_Copa
{
    public partial class frmCadCliente : Form
    {
        public frmCadCliente()
        {
            InitializeComponent();

            //Recuperar diretorio pelo metodo carregarImagem e colocar no nosso txtbx

            TxtBDIR.Text = CarregarImagem();

            //Carregar img no picturebx

            PicImagem.ImageLocation = TxtBDIR.Text;

            PicImagem.Refresh();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmCadCliente_Load(object sender, EventArgs e)
        {

        }


        void MsgInformacao(string conteudo)
        {
            MessageBox.Show(conteudo, "Informação",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void MsgAlerta(string conteudo)
        {
            MessageBox.Show(conteudo, "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void MsgErro(String conteudo, Exception ex)
        {
            string msg = conteudo;

            if (ex != null)
            {
                msg += Environment.NewLine + "Erro original: " + ex.Message;
            }

            MessageBox.Show(msg, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        bool MsgSimNao(string conteudo)
        {
            DialogResult botao =
                MessageBox.Show(conteudo, "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return botao == DialogResult.Yes;

        }

        //Boleano para verificar se o arquivo existe, usando o metodo Exists da classe File
        //, passando o caminho do arquivo como parametro, retornando true ou false
        bool ArquivoExites(string Caminho)
        {
            return File.Exists(Caminho);

        }

        //Metodo para gravar arquivo, recebendo o caminho e o conteudo,
        //usando o metodo WriteAllText da classe File, passando o caminho e o conteudo como parametro
        void GravarArquivo(string Caminho,string Conteudo)
        {
            //Gravar arquivo, validar se a pasta existe, caso não exista criar a pasta     
            string pasta = Path.GetDirectoryName(Caminho);
            if(!Directory.Exists(pasta))
                //usando o metodo CreateDirectory da classe Directory
                Directory.CreateDirectory(pasta);

            //passando o caminho da pasta como parametro
            File.WriteAllText(Caminho, Conteudo);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void BTNSelectFig_Click(object sender, EventArgs e)
        {
            //Seleção de imagem pelo openFileDialog que chama a tela de seleção
            //Recuperar DialogResult
            //Validação botao ok ou cancelar
            //Não precisa de validação de arquivo

            //Botão ok - Apresentar diretorio no textbox
            //FileName retorna o diretorio do arquivo select

            DialogResult retorno = openFileDialog1.ShowDialog();

            if(retorno == DialogResult.OK)
            {
                //Recuperar o diretorio do arquivo selecionado e apresentar no textbox
                TxtBDIR.Text = openFileDialog1.FileName;

                //Apresentar a imagem no picturebox, usando a propriedade ImageLocation,
                //passando o diretorio do arquivo selecionado como parametro
                PicImagem.ImageLocation = TxtBDIR.Text;

                //Atualizar o picturebox, usando o metodo Refresh
                PicImagem.Refresh();
            }
        }

        private void BTNRemoverImage_Click(object sender, EventArgs e)
        {
            //Limpar o textbox e o picturebox,
            //usando a propriedade Text do textbox e a propriedade ImageLocation do picturebox
            TxtBDIR.Text = "";
            //Limpar a imagem do picturebox,
            //usando a propriedade ImageLocation, passando null como parametro
            PicImagem.ImageLocation = null;
            //Atualizar o picturebox, usando o metodo Refresh
            PicImagem.Refresh();
        }

        void SalvarArquivo(string counteudo)
        {
            //3 Info para salvamento de arquivo
            //1 - A pasta raid de aplicação
            //2 - pasta padrão de config
            //3 - nome padrão do arquivo
            string dirPasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuracoes");
            string DirArquivo = Path.Combine(dirPasta, "Config.conf");

            try
            {
                //padrão salvar arquivo, validar directory, criar caso não exista
                if (!Directory.Exists(dirPasta))
                    //Criar pasta, usando o metodo CreateDirectory da classe Directory,
                    //passando o caminho da pasta como parametro
                    Directory.CreateDirectory(dirPasta);


                //Gravar arquivo, usando o metodo WriteAllText da classe File,
                //passando o caminho do arquivo e o conteudo como parametro
                File.WriteAllText(DirArquivo, counteudo);

                MessageBox.Show("Arquivo salvo com sucesso", "Informação");
            }

            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar a configuração." + Environment.NewLine + "Erro original" + ex.Message, "Erro");
            }

        }

            //Metodo para salvar imagem

        void SalvarImagem(string dirImagem)
        {
            SalvarArquivo("Imagem=" + dirImagem);
        }

        public string CarregarImagem()
        {
            //Variavel para diretorio, valor padrao null, caso de erro na leitura retorno nulo gerando erro de tipo dado
            //correção valor de str padrão, caso de erro retorno padrao

            string dirImagem = "";

            //leitura do arquivo de config
            //Pasta Raiz + Pasta Padrão + NA

            string dirArquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuracoes", "Config.conf");

            string conteudo = "";

            if (File.Exists(dirArquivo))
            {
                conteudo = File.ReadAllText(dirArquivo);

            }

            //Recurso replace para substituir string por outra, removendo nome do campos ficando apenas o diretorio

            dirImagem = conteudo.Replace("Imagem=", "");

            return dirImagem;
        }


        void SalvarFigurinhaTxt(string nome, string selecao, string tipodefigurinha, string tipo,string statusObtida,string statusDesejada, string dirImagem)
        {

            string arquivoDePedidosTxt = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"principal", nome + ".txt");
            string pastaDeImagens = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "principal");
         
            try
            {
                // 1. Cria as pastas caso não existam
                if (!Directory.Exists(pastaDeImagens))
                {
                    // Criar pasta, usando o metodo CreateDirectory da classe Directory,
                    Directory.CreateDirectory(pastaDeImagens);
                }

                // 2. Extrai apenas o nome do arquivo da imagem original (ex: "neymar.png")
                string nomeDoArquivo = Path.GetFileName(dirImagem);

                // 3. Monta o caminho de DESTINO (onde ela vai ficar no seu trabalho)
                string caminhoDestino = Path.Combine(pastaDeImagens, nomeDoArquivo);

                // 4. Copia o arquivo do local original (dirImagem) para a sua pasta do trabalho (caminhoDestino)
                // O "true" no final significa que se já existir uma imagem com esse nome lá, ele substitui.
                File.Copy(dirImagem, caminhoDestino, true);

                // 5. Monta a linha do TXT apontando para o NOVO local da imagem (caminhoDestino)
                string conteudoLinha = $"{nome}|{tipo}|{selecao}|{tipodefigurinha}|{statusObtida}|{statusDesejada}|{caminhoDestino}{Environment.NewLine}";

                // 6. Salva a linha no arquivo pedidos.txt
                File.AppendAllText(arquivoDePedidosTxt, conteudoLinha);

                Console.WriteLine("Figurinha e pedido salvos com sucesso no seu Trabalho!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar: {ex.Message}");
            }
        }

        
        private void BTNSalv_Click(object sender, EventArgs e)
        {
            SalvarImagem(TxtBDIR.Text);

            // 2. Coletar os dados da tela (ajuste os nomes dos controles de acordo com o seu Form)
            string nome = TxtFigName.Text; // Ex: TextBox para o nome
            string selecao = CBSelecao.Text;  // Ex: ComboBox que você já tem para seleção
            string tipodefigurinha = CBtipojee.Text; // Ex: ComboBox para o tipo(Jogador, Estadio, Escudo)
            string tipo = CBComumEspecial.Text; // Ex: ComboBox para o tipo (Normal, Brilhante, etc.)
            string statusObtida = CBobt.Checked.ToString(); // Ex: ComboBox Obtida
            string statusDesejada = CBDesj.Checked.ToString(); // Ex: ComboBox Desejada
            string dirImagem = TxtBDIR.Text; // Ex: ComboBox Img

            // 3. Validação simples para não salvar strings vazias
            if (string.IsNullOrWhiteSpace(nome))
            {
                MsgAlerta("Por favor, verifique se o nome está preenchido corretamente.");
                return;
            }

            if (nome.Length < 70)
            {
                MsgAlerta("Por favor, Coloque um nome de até 70 caracteres.");
                return;
            }

            if (string.IsNullOrWhiteSpace(selecao))
            {
                MsgAlerta("Por favor, verifique se a seleção está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tipodefigurinha))
            {
                MsgAlerta("Por favor, verifique se o tipo de figurinha (Jogador,Estadio ou Escudo) está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tipo))
            {
                MsgAlerta("Por favor, verifique se o tipo de figurinha (Comum ou Especial) está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(statusObtida) || string.IsNullOrWhiteSpace(statusDesejada))
            {
                MsgAlerta("Por favor, verifique se o status de Obtida ou Desejada está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(dirImagem))
            {
                MsgAlerta("Por favor, verifique se a imagem está escolhida corretamente.");
                return;
            }

            // 4. Chamar a nova função de salvar em TXT
            SalvarFigurinhaTxt(nome, selecao, tipodefigurinha, tipo, statusObtida, statusDesejada, dirImagem);
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Trabalho_Crud_Album_da_Copa
{
    public partial class frmCadCliente : Form
    {
        public frmCadCliente()
        {
            InitializeComponent();

            //Recuperar diretorio pelo metodo carregarImagem e colocar no nosso txtbx

            TxtBDIR.Text = CarregarImagem();

            //Carregar img no picturebx

            PicImagem.ImageLocation = TxtBDIR.Text;

            PicImagem.Refresh();

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmCadCliente_Load(object sender, EventArgs e)
        {

        }


        void MsgInformacao(string conteudo)
        {
            MessageBox.Show(conteudo, "Informação",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void MsgAlerta(string conteudo)
        {
            MessageBox.Show(conteudo, "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        void MsgErro(String conteudo, Exception ex)
        {
            string msg = conteudo;

            if (ex != null)
            {
                msg += Environment.NewLine + "Erro original: " + ex.Message;
            }

            MessageBox.Show(msg, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        bool MsgSimNao(string conteudo)
        {
            DialogResult botao =
                MessageBox.Show(conteudo, "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            return botao == DialogResult.Yes;

        }

        //Boleano para verificar se o arquivo existe, usando o metodo Exists da classe File
        //, passando o caminho do arquivo como parametro, retornando true ou false
        bool ArquivoExites(string Caminho)
        {
            return File.Exists(Caminho);

        }

        //Metodo para gravar arquivo, recebendo o caminho e o conteudo,
        //usando o metodo WriteAllText da classe File, passando o caminho e o conteudo como parametro
        void GravarArquivo(string Caminho,string Conteudo)
        {
            //Gravar arquivo, validar se a pasta existe, caso não exista criar a pasta     
            string pasta = Path.GetDirectoryName(Caminho);
            if(!Directory.Exists(pasta))
                //usando o metodo CreateDirectory da classe Directory
                Directory.CreateDirectory(pasta);

            //passando o caminho da pasta como parametro
            File.WriteAllText(Caminho, Conteudo);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void BTNSelectFig_Click(object sender, EventArgs e)
        {
            //Seleção de imagem pelo openFileDialog que chama a tela de seleção
            //Recuperar DialogResult
            //Validação botao ok ou cancelar
            //Não precisa de validação de arquivo

            //Botão ok - Apresentar diretorio no textbox
            //FileName retorna o diretorio do arquivo select

            DialogResult retorno = openFileDialog1.ShowDialog();

            if(retorno == DialogResult.OK)
            {
                //Recuperar o diretorio do arquivo selecionado e apresentar no textbox
                TxtBDIR.Text = openFileDialog1.FileName;

                //Apresentar a imagem no picturebox, usando a propriedade ImageLocation,
                //passando o diretorio do arquivo selecionado como parametro
                PicImagem.ImageLocation = TxtBDIR.Text;

                //Atualizar o picturebox, usando o metodo Refresh
                PicImagem.Refresh();
            }
        }

        private void BTNRemoverImage_Click(object sender, EventArgs e)
        {
            //Limpar o textbox e o picturebox,
            //usando a propriedade Text do textbox e a propriedade ImageLocation do picturebox
            TxtBDIR.Text = "";
            //Limpar a imagem do picturebox,
            //usando a propriedade ImageLocation, passando null como parametro
            PicImagem.ImageLocation = null;
            //Atualizar o picturebox, usando o metodo Refresh
            PicImagem.Refresh();
        }

        void SalvarArquivo(string counteudo)
        {
            //3 Info para salvamento de arquivo
            //1 - A pasta raid de aplicação
            //2 - pasta padrão de config
            //3 - nome padrão do arquivo
            string dirPasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuracoes");
            string DirArquivo = Path.Combine(dirPasta, "Config.conf");

            try
            {
                //padrão salvar arquivo, validar directory, criar caso não exista
                if (!Directory.Exists(dirPasta))
                    //Criar pasta, usando o metodo CreateDirectory da classe Directory,
                    //passando o caminho da pasta como parametro
                    Directory.CreateDirectory(dirPasta);


                //Gravar arquivo, usando o metodo WriteAllText da classe File,
                //passando o caminho do arquivo e o conteudo como parametro
                File.WriteAllText(DirArquivo, counteudo);

                MessageBox.Show("Arquivo salvo com sucesso", "Informação");
            }

            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar a configuração." + Environment.NewLine + "Erro original" + ex.Message, "Erro");
            }

        }

            //Metodo para salvar imagem

        void SalvarImagem(string dirImagem)
        {
            SalvarArquivo("Imagem=" + dirImagem);
        }

        public string CarregarImagem()
        {
            //Variavel para diretorio, valor padrao null, caso de erro na leitura retorno nulo gerando erro de tipo dado
            //correção valor de str padrão, caso de erro retorno padrao

            string dirImagem = "";

            //leitura do arquivo de config
            //Pasta Raiz + Pasta Padrão + NA

            string dirArquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuracoes", "Config.conf");

            string conteudo = "";

            if (File.Exists(dirArquivo))
            {
                conteudo = File.ReadAllText(dirArquivo);

            }

            //Recurso replace para substituir string por outra, removendo nome do campos ficando apenas o diretorio

            dirImagem = conteudo.Replace("Imagem=", "");

            return dirImagem;
        }


        void SalvarFigurinhaTxt(string nome, string selecao, string tipodefigurinha, string tipo,string statusObtida,string statusDesejada, string dirImagem)
        {

            string arquivoDePedidosTxt = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"principal", nome + ".txt");
            string pastaDeImagens = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "principal");
         
            try
            {
                // 1. Cria as pastas caso não existam
                if (!Directory.Exists(pastaDeImagens))
                {
                    // Criar pasta, usando o metodo CreateDirectory da classe Directory,
                    Directory.CreateDirectory(pastaDeImagens);
                }

                // 2. Extrai apenas o nome do arquivo da imagem original (ex: "neymar.png")
                string nomeDoArquivo = Path.GetFileName(dirImagem);

                // 3. Monta o caminho de DESTINO (onde ela vai ficar no seu trabalho)
                string caminhoDestino = Path.Combine(pastaDeImagens, nomeDoArquivo);

                // 4. Copia o arquivo do local original (dirImagem) para a sua pasta do trabalho (caminhoDestino)
                // O "true" no final significa que se já existir uma imagem com esse nome lá, ele substitui.
                File.Copy(dirImagem, caminhoDestino, true);

                // 5. Monta a linha do TXT apontando para o NOVO local da imagem (caminhoDestino)
                string conteudoLinha = $"{nome}|{tipo}|{selecao}|{tipodefigurinha}|{statusObtida}|{statusDesejada}|{caminhoDestino}{Environment.NewLine}";

                // 6. Salva a linha no arquivo pedidos.txt
                File.AppendAllText(arquivoDePedidosTxt, conteudoLinha);

                Console.WriteLine("Figurinha e pedido salvos com sucesso no seu Trabalho!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar: {ex.Message}");
            }
        }

        
        private void BTNSalv_Click(object sender, EventArgs e)
        {
            SalvarImagem(TxtBDIR.Text);

            // 2. Coletar os dados da tela (ajuste os nomes dos controles de acordo com o seu Form)
            string nome = TxtFigName.Text; // Ex: TextBox para o nome
            string selecao = CBSelecao.Text;  // Ex: ComboBox que você já tem para seleção
            string tipodefigurinha = CBtipojee.Text; // Ex: ComboBox para o tipo(Jogador, Estadio, Escudo)
            string tipo = CBComumEspecial.Text; // Ex: ComboBox para o tipo (Normal, Brilhante, etc.)
            string statusObtida = CBobt.Checked.ToString(); // Ex: ComboBox Obtida
            string statusDesejada = CBDesj.Checked.ToString(); // Ex: ComboBox Desejada
            string dirImagem = TxtBDIR.Text; // Ex: ComboBox Img

            // 3. Validação simples para não salvar strings vazias
            if (string.IsNullOrWhiteSpace(nome))
            {
                MsgAlerta("Por favor, verifique se o nome está preenchido corretamente.");
                return;
            }

            if (nome.Length < 70)
            {
                MsgAlerta("Por favor, Coloque um nome de até 70 caracteres.");
                return;
            }

            if (string.IsNullOrWhiteSpace(selecao))
            {
                MsgAlerta("Por favor, verifique se a seleção está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tipodefigurinha))
            {
                MsgAlerta("Por favor, verifique se o tipo de figurinha (Jogador,Estadio ou Escudo) está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tipo))
            {
                MsgAlerta("Por favor, verifique se o tipo de figurinha (Comum ou Especial) está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(statusObtida) || string.IsNullOrWhiteSpace(statusDesejada))
            {
                MsgAlerta("Por favor, verifique se o status de Obtida ou Desejada está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(dirImagem))
            {
                MsgAlerta("Por favor, verifique se a imagem está escolhida corretamente.");
                return;
            }

            // 4. Chamar a nova função de salvar em TXT
            SalvarFigurinhaTxt(nome, selecao, tipodefigurinha, tipo, statusObtida, statusDesejada, dirImagem);
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
>>>>>>> Stashed changes
