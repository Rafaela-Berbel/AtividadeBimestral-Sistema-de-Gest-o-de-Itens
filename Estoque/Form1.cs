namespace Estoque
{
    public partial class Form1 : Form
    {

        string[,] estoque = new string[50, 3];
        bool isEdicao = false;
        int N = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        void Cadastrar(string nome, string qntd, string setor)
        {
            estoque[N, 0] = nome;
            estoque[N, 1] = qntd;
            estoque[N, 2] = setor;
            N++;
        }
        private void btSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string quantidade = Convert.ToString(numQuantidade.Value);
            string setor = txtSetor.Text.Trim();
            if (nome.Length == 0 || quantidade.Length == 0 || setor.Length == 0) {
                MessageBox.Show("Preencha os dados corretamente", "estoque");
                return;
            }

            if (!isEdicao)
            {
                Cadastrar(nome, quantidade, setor);
            }
            else
            {
                int linha = Getlinha();
                int id = Convert.ToInt32(dgvEstoque.Rows[linha].Cells["id"].Value);
                id--;
                estoque[id, 0] = nome;
                estoque[id, 1] = quantidade;
                estoque[id, 2] = setor;

            }
            AtualizarGrid();
            LimparForm();
            SalvarArquivo();
        }
        void LimparForm()
        {
            txtNome.Clear();
            numQuantidade.Value = 0;
            txtSetor.Clear();
            lblModo.Text = "Cadastro";
            btRemover.Visible = false;
            isEdicao = false;
        }

        void AtualizarGrid()
        {
            dgvEstoque.Rows.Clear();
            for (int i = 0; i < N; i++)
            {
                DataGridViewRow linha = new DataGridViewRow();
                linha.CreateCells(dgvEstoque);
                linha.Cells[0].Value = i + 1;
                linha.Cells[1].Value = estoque[i, 0];
                linha.Cells[2].Value = estoque[i, 1];
                linha.Cells[3].Value = estoque[i, 2];

                dgvEstoque.Rows.Add(linha);

            }
        }



        private void dgvEstoque_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            isEdicao = true;
            lblModo.Text = "Edição";
            btRemover.Visible = true;
            int linha = Getlinha();
            txtNome.Text = dgvEstoque.Rows[linha].Cells["nome"].Value + "";
            numQuantidade.Value = Convert.ToInt32(dgvEstoque.Rows[linha].Cells["qntd"].Value + "");
            txtSetor.Text = dgvEstoque.Rows[linha].Cells["setor"].Value + "";

        }

        private void dgvEstoque_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btLimpar_Click(object sender, EventArgs e)
        {
            LimparForm();
        }

        private void btRemover_Click(object sender, EventArgs e)
        {
            int linha = Getlinha();
            string nome = dgvEstoque.Rows[linha].Cells["nome"].Value + "";
            DialogResult r =
                MessageBox.Show($" Deseja mesmo escluir o material {nome}?", "Estoque", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvEstoque.Rows[linha].Cells["id"].Value);
                id--;
                for (int i = id; i < N - 1; i++)
                {
                    estoque[i, 0] = estoque[i + 1, 0];
                    estoque[i, 1] = estoque[i + 1, 1];
                    estoque[i, 2] = estoque[i + 1, 2];
                }
                N--;
                AtualizarGrid();
                LimparForm();
                SalvarArquivo();
            }
        }

        void CarregarArquivo()
        {
            string arq = "estoque.txt";
            FileStream f;

            if (!File.Exists(arq))
            {
                f = File.Create(arq);
                f.Close();
            }
            foreach( string line in File.ReadLines(arq))
            {
                string[] dados = line.Split(';');
                Cadastrar(dados[0], dados[1], dados[2]);
            }
            AtualizarGrid();
        }

        void SalvarArquivo()
        {
            string arq = "estoque.txt";

            if (File.Exists(arq))
            {
                File.Delete(arq);
            }
            using (StreamWriter sw = new StreamWriter(arq))
            {
                for (int i = 0; i < N; i++)
                {
                    sw.WriteLine(estoque[i,0] + ";" + estoque[i,1] + ";" + estoque[i,2]);
                }
            }
        }

        private int Getlinha()
        {
            return dgvEstoque.SelectedCells[0].RowIndex;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarArquivo();
        }
    }
}
