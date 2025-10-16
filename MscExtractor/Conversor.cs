using CsvHelper;
using CsvHelper.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace MscExtractor;

internal class Conversor
{
    private string _mscFilePath;
    private NpgsqlConnection _conn;
    private string _remessa;

    public Conversor(string mscFilePath, NpgsqlConnection conn)
    {
        _mscFilePath = mscFilePath;
        _conn = conn;
    }

    public void Convert()
    {
        _remessa = GetRemessa(_mscFilePath);

        ClearTempData();

        ParseTempData();

        ConsolidateTempData();
    }

    private string GetRemessa(string filepath)
    {
        string firstLine = File.ReadLines(filepath).First();
        return firstLine.Split(';')[1].Replace("-", string.Empty);
    }

    private void ClearTempData()
    {
        try
        {
            using (NpgsqlCommand cmd = new NpgsqlCommand("TRUNCATE tmp.msc", _conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao limpar dados temporários:\n\n{ex.Message}");
            throw;
        }
    }

    private void ParseTempData()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ";",
            MissingFieldFound = null,
            BadDataFound = null,
            HeaderValidated = null,
            IgnoreBlankLines = true,
            TrimOptions = TrimOptions.Trim,
            //PrepareHeaderForMatch = args => args.Header.ToLower(),
        };

        using (StreamReader reader = new(_mscFilePath))
        {
            reader.ReadLine(); // Pula a primeira linha
            using (CsvReader csv = new(reader, config))
            {
                var records = csv.GetRecords<MscRecord>();

                NpgsqlTransaction transaction = _conn.BeginTransaction();

                foreach (var record in records)
                {
                    var conta_contabil = record.ContaContabil;
                    string? poder_orgao = null;
                    string? financeiro_permanente = null;
                    string? divida_consolidada = null;
                    string? indicador_exercicio_fonte_recurso = null;
                    string? fonte_recurso = null;
                    string? codigo_acompanhamento_orcamentario = null;
                    string? natureza_receita = null;
                    string? natureza_despesa = null;
                    string? funcao = null;
                    string? subfuncao = null;
                    string? ano_inscricao_restos_a_pagar = null;
                    decimal saldo_inicial = 0m;
                    decimal movimento_debito = 0m;
                    decimal movimento_credito = 0m;
                    decimal saldo_final = 0m;

                    switch (record.TipoInformacaoComplementar1)
                    {
                        case "PO":
                            poder_orgao = record.InformacaoComplementar1; break;
                        case "FP":
                            financeiro_permanente = record.InformacaoComplementar1; break;
                        case "DC":
                            divida_consolidada = record.InformacaoComplementar1; break;
                        case "FR":
                            indicador_exercicio_fonte_recurso = record.InformacaoComplementar1.Substring(0, 1);
                            fonte_recurso = record.InformacaoComplementar1.Substring(1);
                            break;
                        case "CO":
                            codigo_acompanhamento_orcamentario = record.InformacaoComplementar1; break;
                        case "NR":
                            natureza_receita = record.InformacaoComplementar1; break;
                        case "ND":
                            natureza_despesa = record.InformacaoComplementar1; break;
                        case "FS":
                            funcao = record.InformacaoComplementar1.Substring(0, 2);
                            subfuncao = record.InformacaoComplementar1.Substring(3);
                            break;
                        case "AI":
                            ano_inscricao_restos_a_pagar = record.InformacaoComplementar1; break;
                    }

                    switch (record.TipoInformacaoComplementar2)
                    {
                        case "PO":
                            poder_orgao = record.InformacaoComplementar2; break;
                        case "FP":
                            financeiro_permanente = record.InformacaoComplementar2; break;
                        case "DC":
                            divida_consolidada = record.InformacaoComplementar2; break;
                        case "FR":
                            indicador_exercicio_fonte_recurso = record.InformacaoComplementar2.Substring(0, 1);
                            fonte_recurso = record.InformacaoComplementar2.Substring(1);
                            break;
                        case "CO":
                            codigo_acompanhamento_orcamentario = record.InformacaoComplementar2; break;
                        case "NR":
                            natureza_receita = record.InformacaoComplementar2; break;
                        case "ND":
                            natureza_despesa = record.InformacaoComplementar2; break;
                        case "FS":
                            funcao = record.InformacaoComplementar2.Substring(0, 2);
                            subfuncao = record.InformacaoComplementar2.Substring(3);
                            break;
                        case "AI":
                            ano_inscricao_restos_a_pagar = record.InformacaoComplementar2; break;
                    }

                    switch (record.TipoInformacaoComplementar3)
                    {
                        case "PO":
                            poder_orgao = record.InformacaoComplementar3; break;
                        case "FP":
                            financeiro_permanente = record.InformacaoComplementar3; break;
                        case "DC":
                            divida_consolidada = record.InformacaoComplementar3; break;
                        case "FR":
                            indicador_exercicio_fonte_recurso = record.InformacaoComplementar3.Substring(0, 1);
                            fonte_recurso = record.InformacaoComplementar3.Substring(1);
                            break;
                        case "CO":
                            codigo_acompanhamento_orcamentario = record.InformacaoComplementar3; break;
                        case "NR":
                            natureza_receita = record.InformacaoComplementar3; break;
                        case "ND":
                            natureza_despesa = record.InformacaoComplementar3; break;
                        case "FS":
                            funcao = record.InformacaoComplementar3.Substring(0, 2);
                            subfuncao = record.InformacaoComplementar3.Substring(3);
                            break;
                        case "AI":
                            ano_inscricao_restos_a_pagar = record.InformacaoComplementar3; break;
                    }

                    switch (record.TipoInformacaoComplementar4)
                    {
                        case "PO":
                            poder_orgao = record.InformacaoComplementar4; break;
                        case "FP":
                            financeiro_permanente = record.InformacaoComplementar4; break;
                        case "DC":
                            divida_consolidada = record.InformacaoComplementar4; break;
                        case "FR":
                            indicador_exercicio_fonte_recurso = record.InformacaoComplementar4.Substring(0, 1);
                            fonte_recurso = record.InformacaoComplementar4.Substring(1);
                            break;
                        case "CO":
                            codigo_acompanhamento_orcamentario = record.InformacaoComplementar4; break;
                        case "NR":
                            natureza_receita = record.InformacaoComplementar4; break;
                        case "ND":
                            natureza_despesa = record.InformacaoComplementar4; break;
                        case "FS":
                            funcao = record.InformacaoComplementar4.Substring(0, 2);
                            subfuncao = record.InformacaoComplementar4.Substring(3);
                            break;
                        case "AI":
                            ano_inscricao_restos_a_pagar = record.InformacaoComplementar4; break;
                    }

                    switch (record.TipoInformacaoComplementar5)
                    {
                        case "PO":
                            poder_orgao = record.InformacaoComplementar5; break;
                        case "FP":
                            financeiro_permanente = record.InformacaoComplementar5; break;
                        case "DC":
                            divida_consolidada = record.InformacaoComplementar5; break;
                        case "FR":
                            indicador_exercicio_fonte_recurso = record.InformacaoComplementar5.Substring(0, 1);
                            fonte_recurso = record.InformacaoComplementar5.Substring(1);
                            break;
                        case "CO":
                            codigo_acompanhamento_orcamentario = record.InformacaoComplementar5; break;
                        case "NR":
                            natureza_receita = record.InformacaoComplementar5; break;
                        case "ND":
                            natureza_despesa = record.InformacaoComplementar5; break;
                        case "FS":
                            funcao = record.InformacaoComplementar5.Substring(0, 2);
                            subfuncao = record.InformacaoComplementar5.Substring(3);
                            break;
                        case "AI":
                            ano_inscricao_restos_a_pagar = record.InformacaoComplementar5; break;
                    }

                    switch (record.TipoInformacaoComplementar6)
                    {
                        case "PO":
                            poder_orgao = record.InformacaoComplementar6; break;
                        case "FP":
                            financeiro_permanente = record.InformacaoComplementar6; break;
                        case "DC":
                            divida_consolidada = record.InformacaoComplementar6; break;
                        case "FR":
                            indicador_exercicio_fonte_recurso = record.InformacaoComplementar6.Substring(0, 1);
                            fonte_recurso = record.InformacaoComplementar6.Substring(1);
                            break;
                        case "CO":
                            codigo_acompanhamento_orcamentario = record.InformacaoComplementar6; break;
                        case "NR":
                            natureza_receita = record.InformacaoComplementar6; break;
                        case "ND":
                            natureza_despesa = record.InformacaoComplementar6; break;
                        case "FS":
                            funcao = record.InformacaoComplementar6.Substring(0, 2);
                            subfuncao = record.InformacaoComplementar6.Substring(3);
                            break;
                        case "AI":
                            ano_inscricao_restos_a_pagar = record.InformacaoComplementar6; break;
                    }

                    switch (record.TipoValor)
                    {
                        case "beginning_balance":
                            saldo_inicial = record.Valor;
                            switch (record.NaturezaValor)
                            {
                                case "D":
                                    switch (record.ContaContabil.Substring(0, 1))
                                    {
                                        case "2":
                                        case "4":
                                        case "6":
                                        case "8":
                                            saldo_inicial = saldo_inicial * -1; break;
                                    }
                                    break;
                                case "C":
                                    switch (record.ContaContabil.Substring(0, 1))
                                    {
                                        case "1":
                                        case "3":
                                        case "5":
                                        case "7":
                                            saldo_inicial = saldo_inicial * -1; break;
                                    }
                                    break;
                            }
                            break;
                        case "ending_balance":
                            saldo_final = record.Valor;
                            switch (record.NaturezaValor)
                            {
                                case "D":
                                    switch (record.ContaContabil.Substring(0, 1))
                                    {
                                        case "2":
                                        case "4":
                                        case "6":
                                        case "8":
                                            saldo_final = saldo_final * -1; break;
                                    }
                                    break;
                                case "C":
                                    switch (record.ContaContabil.Substring(0, 1))
                                    {
                                        case "1":
                                        case "3":
                                        case "5":
                                        case "7":
                                            saldo_final = saldo_final * -1; break;
                                    }
                                    break;
                            }
                            break;
                        case "period_change":
                            switch (record.NaturezaValor)
                            {
                                case "D":
                                    movimento_debito = record.Valor; break;
                                case "C":
                                    movimento_credito = record.Valor; break;
                            }
                            break;
                    }

                    string sql = $"insert into tmp.msc (remessa, conta_contabil, poder_orgao, financeiro_permanente, divida_consolidada, indicador_exercicio_fonte_recurso, fonte_recurso, codigo_acompanhamento_orcamentario, natureza_receita, natureza_despesa, funcao, subfuncao, ano_inscricao_restos_a_pagar, saldo_inicial, movimento_debito, movimento_credito, saldo_final) values({_remessa}, '{conta_contabil}', {poder_orgao}, {financeiro_permanente ?? "NULL"}, {divida_consolidada ?? "NULL"}, {indicador_exercicio_fonte_recurso ?? "NULL"}, {fonte_recurso ?? "NULL"}, {codigo_acompanhamento_orcamentario ?? "NULL"}, '{natureza_receita}', '{natureza_despesa}', {funcao ?? "NULL"}, {subfuncao ?? "NULL"}, {ano_inscricao_restos_a_pagar ?? "NULL"}, {saldo_inicial.ToString(CultureInfo.InvariantCulture)}, {movimento_debito.ToString(CultureInfo.InvariantCulture)}, {movimento_credito.ToString(CultureInfo.InvariantCulture)}, {saldo_final.ToString(CultureInfo.InvariantCulture)});";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, _conn, transaction))
                    {
                        cmd.ExecuteNonQuery();
                    }

                }
                transaction.Commit();
            }
        }
    }

    private void ConsolidateTempData()
    {
        using (NpgsqlCommand cmd = new NpgsqlCommand($"delete from msc.msc where remessa = {_remessa}", _conn))
        {
            cmd.ExecuteNonQuery();
        }

        string sql = $@"
INSERT INTO msc.msc (
remessa,
conta_contabil,
poder_orgao,
financeiro_permanente,
divida_consolidada,
indicador_exercicio_fonte_recurso,
fonte_recurso,
codigo_acompanhamento_orcamentario,
natureza_receita,
natureza_despesa,
funcao,
subfuncao,
ano_inscricao_restos_a_pagar,
saldo_inicial,
movimento_debito,
movimento_credito,
saldo_final
)
SELECT
remessa,
conta_contabil,
poder_orgao,
financeiro_permanente,
divida_consolidada,
indicador_exercicio_fonte_recurso,
fonte_recurso,
codigo_acompanhamento_orcamentario,
natureza_receita,
natureza_despesa,
funcao,
subfuncao,
ano_inscricao_restos_a_pagar,
SUM(saldo_inicial) AS saldo_inicial,
SUM(movimento_debito) AS movimento_debito,
SUM(movimento_credito) AS movimento_credito,
SUM(saldo_final) AS saldo_final
FROM tmp.msc
GROUP BY
remessa,
conta_contabil,
poder_orgao,
financeiro_permanente,
divida_consolidada,
indicador_exercicio_fonte_recurso,
fonte_recurso,
codigo_acompanhamento_orcamentario,
natureza_receita,
natureza_despesa,
funcao,
subfuncao,
ano_inscricao_restos_a_pagar
        ";
        using (NpgsqlCommand cmd1 = new NpgsqlCommand(sql, _conn))
        {
            cmd1.ExecuteNonQuery();
        }
    }
}

public class MscRecord
{
    public string ContaContabil { get; set; }
    public string? InformacaoComplementar1 { get; set; }
    public string? TipoInformacaoComplementar1 { get; set; }
    public string? InformacaoComplementar2 { get; set; }
    public string? TipoInformacaoComplementar2 { get; set; }
    public string? InformacaoComplementar3 { get; set; }
    public string? TipoInformacaoComplementar3 { get; set; }
    public string? InformacaoComplementar4 { get; set; }
    public string? TipoInformacaoComplementar4 { get; set; }
    public string? InformacaoComplementar5 { get; set; }
    public string? TipoInformacaoComplementar5 { get; set; }
    public string? InformacaoComplementar6 { get; set; }
    public string? TipoInformacaoComplementar6 { get; set; }
    public decimal Valor { get; set; }
    public string TipoValor { get; set; }
    public string NaturezaValor { get; set; }

}