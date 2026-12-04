const apiUrl = "/api/Auth";

if(sessionStorage.getItem("token")){
    window.location.href = "painel.html";
}

async function registrar(){  
    const NomeUsuario = document.getElementById("authUsuario").value;
    const senha = document.getElementById("authSenha").value;


    if(!NomeUsuario || !senha){
        alert("Preencha os campos para se cadastrar");
        return;
    }

    try{
        const resposta = await fetch(`${apiUrl}/registrar`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({NomeUsuario, senha})
        });

        const dados = await resposta.json();

        console.log(dados);
        

        if(resposta.ok){
            alert("Agora clique em entrar");
        }else{
            alert("Erro ao cadastrar usuario");
        }
    } catch (erro){
        console.error(erro);
    }
    
}


async function login(){
    
    const NomeUsuario = document.getElementById("authUsuario").value;
    const senha = document.getElementById("authSenha").value;

    if(!NomeUsuario || !senha){
        alert("Preencha os campos para logar");
        return;
    }

    try{
        const resposta = await fetch(`${apiUrl}/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({NomeUsuario, senha})
        });

        const dados = await resposta.json();

        if(resposta.ok){
            sessionStorage.setItem("token", dados.token);
            sessionStorage.setItem("usuario", dados.NomeUsuario);

            window.location.href = "index.html";
        }else{
            alert(dados.erro || "Erro ao encontrar usuario");
        }
    } catch (erro){
        console.error(erro);
    }
}