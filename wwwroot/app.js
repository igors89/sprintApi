const alunoUrl = "/api/Aluno";
const professorUrl = "/api/Professor";
const notaUrl = "/api/Nota";

if(sessionStorage.getItem("token") == null)
    window.location.href = "index.html";

function logout() {
    sessionStorage.removeItem("token");
    sessionStorage.removeItem("usuario");
    window.location.href("index.html");
}

async function carregarAlunos() {
    try {
        const resposta = await fetch(alunoUrl);
        const livros = await resposta.json();
        const tbody = document.getElementById("tabelaCorpo");
        tbody.innerHTML = "";

        livros.forEach(aluno => {
            tbody.innerHTML += `
                <tr>
                    <td>${aluno.id}</td>
                    <td>${aluno.nome}</td>
                    <td>${aluno.matricula}</td>
                    <td>
                        <button onclick="prepararEdicao(${aluno.id})">Editar</button>
                        <button onclick="removerAluno(${aluno.id})">Excluir</button>
                    </td>
                </tr>
            `;
        });
    } catch (error) {
        alert("Erro ao buscar os dados!");
        console.error(error);
    }
}

async function cadastrarAluno() {
    const token = document.getElementById('inputToken').value;
    const titulo = document.getElementById('livroTitulo').value;
    const Autor = document.getElementById('livroAutor').value;
    const Ano = document.getElementById('livroAno').value;
    const CategoriaId = document.getElementById('livroCategoriaId').value;

    if (!token) {
        alert("Acesso negado: token inválido!");
        return;
    }

    const novoLivro = {
        titulo: titulo,
        autor: Autor,
        anoPublicacao: Ano,
        categoriaId: CategoriaId
    }

    try {
        const resposta = await fetch(apiUrl,{
            method: "POST",
            headers:{
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(novoLivro)
        });

        if (resposta.ok) {
            alert("Novo livro cadastrado.");
            carregarLivros();
        } else {
            alert("Erro: token inválido ou expirado");
        }
    } catch (error) {
        console.error(error);
    }
}

async function prepararEdicao(id) {
    const resposta = await fetch(apiUrl);
    const livros = await resposta.json();
    const livro = livros.find(l => l.id === id);

    if(!livro)
        return;
    
}

async function editarLivro() {
    const token = document.getElementById('inputToken').value;
    const id = document.getElementById('livroId').value;
    const titulo = document.getElementById('livroTitulo').value;
    const Autor = document.getElementById('livroAutor').value;
    const Ano = document.getElementById('livroAno').value;
    const CategoriaId = document.getElementById('livroCategoriaId').value;

    if (!token) {
        alert("Acesso negado: Token inválido");
        return;
    }

    const livro = {
        titulo: titulo,
        autor: Autor,
        anoPublicacao: Ano,
        categoriaId: CategoriaId
    }

    try {
        const resposta = await fetch(`${apiUrl}/${id}`,{
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(livro)
        });
        if (resposta.ok) {
            alert("Livro atualizado.");
            carregarLivros();
        } else {
            alert("Erro: token inválido ou expirado");
        }
    } catch (error) {
        console.error(error);
    }
}

async function removerLivro(id) {
    
    const token = document.getElementById('inputToken').value;

    if (!token) {
        alert("Acesso negado: token inválido!");
        return;
    }

    try {
        const resposta = await fetch(`${apiUrl}/${id}`,{
            method: "DELETE",
            headers:{
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
        });
    
        if (resposta.ok) {
            alert("Livro apagado com sucesso!");
            carregarLivros();
        } else {
            alert("Erro: token inválido ou expirado");
        }
    } catch (error) {
        console.error(error);
    }

}

carregarLivros();