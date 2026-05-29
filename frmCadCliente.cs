using System;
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

        bool ArquivoExites(string Caminho)
        {
            return File.Exists(Caminho);

        }

        void GravarArquivo(string Caminho,string Conteudo)
        {
            string pasta = Path.GetDirectoryName(Caminho);
            if(!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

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
                TxtBDIR.Text = openFileDialog1.FileName;

                PicImagem.ImageLocation = TxtBDIR.Text;

                PicImagem.Refresh();
            }
        }

        private void BTNRemoverImage_Click(object sender, EventArgs e)
        {
            TxtBDIR.Text = "";
            PicImagem.ImageLocation = null;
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
                    Directory.CreateDirectory(dirPasta);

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

        void SalvarFigurinhaTxt(string nome, string selecao, string tipodefigurinha, string tipo, string status, string dirImagem)
        {
            // Define a pasta "Dados" e o arquivo "Figurinhas.txt"
            string dirPasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Dados");
            string dirArquivo = Path.Combine(dirPasta, "Figurinhas.txt");

            try
            {
                // Valida se o diretório existe; se não, cria a pasta
                if (!Directory.Exists(dirPasta))
                    Directory.CreateDirectory(dirPasta);

                // Formata o conteúdo separando por '|' (Pipe)
                // Exemplo: Neymar|Brasil|Brilhante|Obtida|C:\Imagens\neymar.jpg
                string conteudoLinha = $"{nome}|{selecao}|{tipo}|{status}|{dirImagem}{Environment.NewLine}";

                // AppendAllText adiciona a linha ao final do arquivo sem apagar as antigas
                File.AppendAllText(dirArquivo, conteudoLinha);

                MsgInformacao("Figurinha salva com sucesso no arquivo TXT!");
            }
            catch (Exception ex)
            {
                MsgErro("Falha ao salvar a figurinha em formato TXT.", ex);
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
            string status = Text; // Ex: ComboBox Obtida ou Desejada
            string dirImagem = TxtBDIR.Text; // Ex: ComboBox Img

            // 3. Validação simples para não salvar figurinha sem tipo
            if (string.IsNullOrWhiteSpace(nome))
            {
                MsgAlerta("Por favor, verifique se o nome está preenchido corretamente.");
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

            if (string.IsNullOrWhiteSpace(status))
            {
                MsgAlerta("Por favor, verifique se o status está preenchido corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(dirImagem))
            {
                MsgAlerta("Por favor, verifique se a imagem está escolhida corretamente.");
                return;
            }

            // 4. Chamar a nova função de salvar em TXT
            SalvarFigurinhaTxt(nome, selecao, tipodefigurinha, tipo, status, dirImagem);
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
