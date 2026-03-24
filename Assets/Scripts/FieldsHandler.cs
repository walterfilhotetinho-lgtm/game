using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class FieldsHandler : MonoBehaviour
{
    private const string URL = "https://scriptcase99.containersol.com.br/scriptcase/app/Trilha/api/api.php?action=send_curriculo";
    private const string TOKEN = "5dc3fed83c1a5256167f185ab5cdd0549aaff8c4d3df923c88dc0e8bb4655955";
    
    private const string CAMPO_CPF = "cpf";
    private const string CAMPO_NOME = "nome";
    private const string CAMPO_IDADE = "idade";
    private const string CAMPO_GENERO = "genero";
    private const string CAMPO_NIVEL_EDUCACIONAL = "n�vel_educacional";
    private const string CAMPO_ENDERE�O_BAIRRO = "endereco_bairro";
    private const string CAMPO_ENDERE�O_ZONA = "endereco_zona";
    private const string CAMPO_VULNERABILIDADE = "condi��o_vulnerabilidade";
    private const string CAMPO_SITUACAO_ACOLHIMENTO = "situacao_acolhimento";
    private const string CAMPO_AVATAR = "avatar_tipo";
    private const string CAMPO_CURSOS1 = "cursos1_curso";
    private const string CAMPO_CURSOS2 = "cursos2_curso";
    private const string CAMPO_CURSOS3 = "cursos3_curso";
    private const string CAMPO_CURSOS4 = "cursos4_curso";
    private const string CAMPO_HABILIDADES = "habilidades";
    private const string CAMPO_CERTIFICACOES = "certificacoes";
    private const string CAMPO_DISPONIBILIDADE = "disponibilidade";
    private const string CAMPO_HISTORICO_TRABALHO = "historico_trabalho";
    private const string CAMPO_PROGRAMA_ESTAGIO = "programa_estagio";
    private const string CAMPO_ATIVIDADE_VOLUNTARIA = "atividade_voluntaria";
    private const string CAMPO_STATUS_EMPREGABILIDADE = "status_empregabilidade";
    private const string CAMPO_AREA_INTERESSE = "area_interesse";
    private const string CAMPO_EMPRESAS_PARCEIRAS = "empresas_parceiras";
    private const string CAMPO_VULNERABILIDADE_SOCIOECONOMICA = "vulnerabilidade_socioeconomica";
    private const string CAMPO_RENDA_FAMILIAR = "renda_familiar";
    private const string CAMPO_ACESSO_RECURSOS = "acesso_recursos";
    private const string CAMPO_ACESSO_INTERNET = "acesso_internet";
    private const string CAMPO_ACESSIBILIDADE_NECESSARIA = "acessibilidade_necessaria";
    private const string CAMPO_SITUACAO_SAUDE = "situacao_saude";

    [SerializeField]
    private TMP_InputField m_dataNascimento;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GenerateJSON()
    {
        JsonCadastro json = new JsonCadastro(PlayerPrefs.GetString(CAMPO_CPF), PlayerPrefs.GetString(CAMPO_NOME), PlayerPrefs.GetString(CAMPO_IDADE), PlayerPrefs.GetInt(CAMPO_GENERO),
            PlayerPrefs.GetInt(CAMPO_VULNERABILIDADE), PlayerPrefs.GetInt(CAMPO_SITUACAO_ACOLHIMENTO),
            PlayerPrefs.GetInt(CAMPO_AVATAR), PlayerPrefs.GetInt(CAMPO_NIVEL_EDUCACIONAL), PlayerPrefs.GetString(CAMPO_CURSOS1), PlayerPrefs.GetString(CAMPO_CURSOS2), PlayerPrefs.GetString(CAMPO_CURSOS3), PlayerPrefs.GetString(CAMPO_CURSOS4),
            PlayerPrefs.GetString(CAMPO_HABILIDADES), PlayerPrefs.GetString(CAMPO_CERTIFICACOES), PlayerPrefs.GetInt(CAMPO_DISPONIBILIDADE), PlayerPrefs.GetInt(CAMPO_HISTORICO_TRABALHO),
            PlayerPrefs.GetInt(CAMPO_PROGRAMA_ESTAGIO), PlayerPrefs.GetInt(CAMPO_ATIVIDADE_VOLUNTARIA), PlayerPrefs.GetInt(CAMPO_STATUS_EMPREGABILIDADE), PlayerPrefs.GetInt(CAMPO_AREA_INTERESSE),
            PlayerPrefs.GetString(CAMPO_EMPRESAS_PARCEIRAS), PlayerPrefs.GetInt(CAMPO_VULNERABILIDADE_SOCIOECONOMICA), PlayerPrefs.GetInt(CAMPO_RENDA_FAMILIAR), PlayerPrefs.GetInt(CAMPO_ACESSO_RECURSOS),
            PlayerPrefs.GetInt(CAMPO_ACESSO_INTERNET), PlayerPrefs.GetInt(CAMPO_ACESSIBILIDADE_NECESSARIA), PlayerPrefs.GetString(CAMPO_SITUACAO_SAUDE));
        Debug.Log(JsonUtility.ToJson(json));
        Curriculo curriculo = new Curriculo(json,TOKEN);
        //File.WriteAllText(Application.streamingAssetsPath + ".json", JsonUtility.ToJson(curriculo));
        StartCoroutine(Post(URL, JsonUtility.ToJson(curriculo)));
    }
    IEnumerator Post(string url, string bodyJsonString)
    {
        var request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(bodyJsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        yield return request.SendWebRequest();
        Debug.Log("Status Code: " + request.responseCode);
    }

    public void SetCPFValue(string value)
    {
        PlayerPrefs.SetString(CAMPO_CPF, value);
    }
    public void SetNomeValue(string value)
    {
        PlayerPrefs.SetString(CAMPO_NOME, value);
    }
    public void SetIdadeValue(string value)
    {
        DateTime date;
        if (DateTime.TryParseExact(value, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        { 
            string formattedDate = date.ToString("dd-MM-yyyy");
            m_dataNascimento.text = formattedDate;
            Debug.Log(date.ToString("yyyy-MM-dd"));
            PlayerPrefs.SetString(CAMPO_IDADE, date.ToString("yyyy-MM-dd"));
        }

    }
    public void SetGeneroValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_GENERO, value);
    }
    public void SetVulnerabilidadeValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_VULNERABILIDADE, value);
    }
    public void SetNivelEscolaridadeValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_NIVEL_EDUCACIONAL, value);
    }
    public void SetSituacaoAcolhimentoValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_SITUACAO_ACOLHIMENTO, value);
    }
    public void SetAvatarValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_AVATAR, value);
    }
    public void SetCursos1Value(string value)
    {
        PlayerPrefs.SetString(CAMPO_CURSOS1, value);
    }
    public void SetCursos2Value(string value)
    {
        PlayerPrefs.SetString(CAMPO_CURSOS2, value);
    }
    public void SetCursos3Value(string value)
    {
        PlayerPrefs.SetString(CAMPO_CURSOS3, value);
    }
    public void SetCursos4Value(string value)
    {
        PlayerPrefs.SetString(CAMPO_CURSOS4, value);
    }
    public void SetHabilidadesValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_HABILIDADES, value);
    }
    public void SetCertificadoValue(string value)
    {
        PlayerPrefs.SetString(CAMPO_CERTIFICACOES, value);
    }
    public void SetDisponibilidadeValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_DISPONIBILIDADE, value);
    }
    public void SetHistTrabalhoValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_HISTORICO_TRABALHO, value);
    }
    public void SetProgramaEstagioValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_PROGRAMA_ESTAGIO, value);
    }
    public void SetAtvdVoluntariaValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_ATIVIDADE_VOLUNTARIA, value);
    }
    public void SetStatusEmpregValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_STATUS_EMPREGABILIDADE, value);
    }
    public void SetAreaInteresseValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_AREA_INTERESSE, value);
    }
    public void SetVulnerabilidadeSocioeconimicaValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_VULNERABILIDADE_SOCIOECONOMICA, value);
    }
    public void SetRendaFamiliarValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_RENDA_FAMILIAR, value);
    }
    public void SetAcessoRecursoValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_ACESSO_RECURSOS, value);
    }
    public void SetAcessoInternetValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_ACESSO_INTERNET, value);
    }
    public void SetAcessibilidadeNecessariaValue(int value)
    {
        PlayerPrefs.SetInt(CAMPO_ACESSIBILIDADE_NECESSARIA, value);
    }
    public void SetSituacaoSaudeValue(string value)
    {
        PlayerPrefs.SetString(CAMPO_SITUACAO_SAUDE, value);
    }

    [Serializable]
    public class Curriculo
    {
        public JsonCadastro curriculo;
        public string token;

        public Curriculo(JsonCadastro curriculo, string token)
        {
            this.curriculo = curriculo;
            this.token = token;
        }
    }
        [Serializable]
    public class JsonCadastro
    {
        public string cpf;
        public string nome;
        public string nascimento;
        public int genero;
        //public int nivel_educacional;
        //public int condi��o_vulnerabilidade;
        public int situacaoacolhimento;
        //public int avatar_tipo;
        public int escolaridade;
        public string curso1_nome;
        public string curso2_nome;
        public string curso3_nome;
        public string curso4_nome;
        public string habilidade;
        public string certificacoes;
        public int disponibilidade;
        public int historicotrabalho;
        public int programaestagio;
        public int atividadevoluntaria;
        public int statusempregabilidade;
        public int areainteresse;
        public string empresas_parceiras;
        public int vulnerabilidadesocial;
        public int rendafamiliar;
        public int acessorecursosbasicos;
        public int acessointernet;
        public int acessibilidadenecessaria;
        //public string situacao_saude;

        public JsonCadastro(string cpf,string nome, string idade, int genero, int condi��o_vulnerabilidade, int situacao_acolhimento, int avatar_tipo, int nivel_escolaridade, string cursos1, string cursos2, string cursos3, string cursos4, string habilidades, string certificacoes, int disponibilidade, int historico_trabalho, int programa_estagio, int atividade_voluntaria, int status_empregabilidade, int area_interesse, string empresas_parceiras, int vulnerabilidade_socioeconomica, int renda_familiar, int acesso_recursos, int acesso_internet, int acessibilidade_necessaria, string situacao_saude)
        {
            this.cpf = cpf;
            this.nome = nome;
            this.nascimento = idade;
            this.genero = genero;
            //this.nivel_educacional = nivel_educacional;
            //this.condi��o_vulnerabilidade = condi��o_vulnerabilidade;
            this.situacaoacolhimento = situacao_acolhimento;
            //this.avatar_tipo = avatar_tipo;
            this.escolaridade = nivel_escolaridade;
            this.curso1_nome = cursos1;
            this.curso2_nome = cursos2;
            this.curso3_nome = cursos3;
            this.curso4_nome = cursos4;
            this.habilidade = habilidades;
            this.certificacoes = certificacoes;
            this.disponibilidade = disponibilidade;
            this.historicotrabalho = historico_trabalho;
            this.programaestagio = programa_estagio;
            this.atividadevoluntaria = atividade_voluntaria;
            this.statusempregabilidade = status_empregabilidade;
            this.areainteresse = area_interesse;
            this.empresas_parceiras = empresas_parceiras;
            this.vulnerabilidadesocial = vulnerabilidade_socioeconomica;
            this.rendafamiliar = renda_familiar;
            this.acessorecursosbasicos = acesso_recursos;
            this.acessointernet = acesso_internet;
            this.acessibilidadenecessaria = acessibilidade_necessaria;
            //this.situacao_saude = situacao_saude;
        }
    }

}
