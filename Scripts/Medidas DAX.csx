// ==========================================================
// SUPPLYWAVE — MEDIDAS BASE (TABELA 'Medidas')
// ==========================================================

// Localiza a tabela 'Medidas'
var medidas = Model.Tables.FirstOrDefault(t => t.Name == "Medidas");
if (medidas == null)
{
    throw new Exception("A tabela 'Medidas' não existe. Crie-a primeiro no Power BI antes de rodar este script.");
}

// ==========================================================
// CRIA COLUNA CALCULADA PARA HISTOGRAMA
// ==========================================================

var fact = Model.Tables["FactEntregas"];
fact.AddCalculatedColumn(
    "LeadTimeDias",
    "VAR DataPedido = FactEntregas[Data_Pedido] " +
    "VAR DataEntrega = FactEntregas[Data_Entrega_Realizada] " +
    "RETURN " +
    "IF( " +
    "    OR( ISBLANK(DataPedido), ISBLANK(DataEntrega) ), " +
    "    BLANK(), " +
    "    DATEDIFF(DataPedido, DataEntrega, DAY) " +
    ")"
);


// ==========================================================
// 01 - VOLUME
// ==========================================================

var m_TotalEntregas = medidas.AddMeasure(
    "Total Entregas",
    "COUNTROWS(FactEntregas)"
);
m_TotalEntregas.DisplayFolder = "01 - Volume";


// ==========================================================
// 02 - PERFORMANCE
// ==========================================================

var m_EntregasNoPrazo = medidas.AddMeasure(
    "Entregas No Prazo",
    "CALCULATE([Total Entregas], FactEntregas[Status_Entrega] = \"No Prazo\")"
);
m_EntregasNoPrazo.DisplayFolder = "02 - Performance";

var m_PercNoPrazo = medidas.AddMeasure(
    "% No Prazo",
    "DIVIDE([Entregas No Prazo], [Total Entregas])"
);
m_PercNoPrazo.DisplayFolder = "02 - Performance";

var m_EntregasAtrasadas = medidas.AddMeasure(
    "Entregas Atrasadas",
    "CALCULATE([Total Entregas], FactEntregas[Status_Entrega] = \"Atrasado\")"
);
m_EntregasAtrasadas.DisplayFolder = "02 - Performance";

var m_PercAtrasadas = medidas.AddMeasure(
    "% Atrasadas",
    "DIVIDE([Entregas Atrasadas], [Total Entregas])"
);
m_PercAtrasadas.DisplayFolder = "02 - Performance";

var m_EntregasAntecipadas = medidas.AddMeasure(
    "Entregas Antecipadas",
    "CALCULATE([Total Entregas], FactEntregas[Status_Entrega] = \"Antecipado\")"
);
m_EntregasAntecipadas.DisplayFolder = "02 - Performance";

var m_PercAntecipadas = medidas.AddMeasure(
    "% Antecipadas",
    "DIVIDE([Entregas Antecipadas], [Total Entregas])"
);
m_PercAntecipadas.DisplayFolder = "02 - Performance";


// ==========================================================
// 03 - LEAD TIME
// ==========================================================

var m_LeadTimeMedio = medidas.AddMeasure(
    "Lead Time Médio",
    "AVERAGEX(FactEntregas, DATEDIFF(FactEntregas[Data_Pedido], FactEntregas[Data_Entrega_Realizada], DAY))"
);
m_LeadTimeMedio.DisplayFolder = "03 - Lead Time";

var m_LeadTimePrevisto = medidas.AddMeasure(
    "Lead Time Previsto",
    "AVERAGEX(FactEntregas, DATEDIFF(FactEntregas[Data_Pedido], FactEntregas[Data_Entrega_Prevista], DAY))"
);
m_LeadTimePrevisto.DisplayFolder = "03 - Lead Time";

var m_DesvioMedio = medidas.AddMeasure(
    "Desvio Médio",
    "AVERAGEX(FactEntregas, DATEDIFF(FactEntregas[Data_Entrega_Prevista], FactEntregas[Data_Entrega_Realizada], DAY))"
);
m_DesvioMedio.DisplayFolder = "03 - Lead Time";

// Medida para Histograma
var m_ContagemEntregasHist = medidas.AddMeasure(
    "Contagem de Entregas (Histograma)",
    "COUNTROWS(FactEntregas)"
);
m_ContagemEntregasHist.DisplayFolder = "03 - Lead Time";


// ==========================================================
// 04 - ATRASOS
// ==========================================================

var m_AtrasoDias = medidas.AddMeasure(
    "Atraso (dias)",
    "AVERAGEX(FactEntregas, DATEDIFF(FactEntregas[Data_Entrega_Prevista], FactEntregas[Data_Entrega_Realizada], DAY))"
);
m_AtrasoDias.DisplayFolder = "04 - Atrasos";

var m_AtrasosPorEquipe = medidas.AddMeasure(
    "Atrasos por Equipe",
    "CALCULATE([Entregas Atrasadas], ALLEXCEPT(FactEntregas, FactEntregas[Equipe_Entrega]))"
);
m_AtrasosPorEquipe.DisplayFolder = "04 - Atrasos";

var m_AtrasosPorCanal = medidas.AddMeasure(
    "Atrasos por Canal",
    "CALCULATE([Entregas Atrasadas], ALLEXCEPT(FactEntregas, FactEntregas[Canal_Entrega]))"
);
m_AtrasosPorCanal.DisplayFolder = "04 - Atrasos";


// ==========================================================
// 05 - GEOGRAFIA
// ==========================================================

var m_EntregasPorCidade = medidas.AddMeasure(
    "Entregas por Cidade",
    "CALCULATE([Total Entregas], ALLEXCEPT(FactEntregas, FactEntregas[ID_Cidade]))"
);
m_EntregasPorCidade.DisplayFolder = "05 - Geografia";

var m_PercAtrasoPorCidade = medidas.AddMeasure(
    "% Atraso por Cidade",
    "DIVIDE([Entregas Atrasadas], [Total Entregas])"
);
m_PercAtrasoPorCidade.DisplayFolder = "05 - Geografia";


// ==========================================================
// 06 - AUXILIARES
// ==========================================================

var m_DataSelecionada = medidas.AddMeasure(
    "Data Selecionada",
    "MAX(DimTempo[Data])"
);
m_DataSelecionada.DisplayFolder = "06 - Auxiliares";

var m_DiasNoPeriodo = medidas.AddMeasure(
    "Dias no Período",
    "COUNTROWS(DimTempo)"
);
m_DiasNoPeriodo.DisplayFolder = "06 - Auxiliares";


// ==========================================================
// 07 - OPERACAO (REFATORADO)
// ==========================================================

// Entregas por Dia
var m_EntregasPorDia = medidas.AddMeasure(
    "Entregas por Dia",
    "DIVIDE([Total Entregas], [Dias no Período])"
);
m_EntregasPorDia.DisplayFolder = "07 - Operação";

// Lead Time Real
var m_LeadTimeReal = medidas.AddMeasure(
    "Lead Time Real",
    "[Lead Time Médio]"
);
m_LeadTimeReal.DisplayFolder = "07 - Operação";

// % Antecipadas (Operação)
var m_PercAntecipadas_Operacao = medidas.AddMeasure(
    "% Antecipadas (Operação)",
    "[% Antecipadas]"
);
m_PercAntecipadas_Operacao.DisplayFolder = "07 - Operação";

// Lead Time por Equipe
var m_LeadTimePorEquipe = medidas.AddMeasure(
    "Lead Time por Equipe",
    "CALCULATE([Lead Time Médio], ALLEXCEPT(FactEntregas, FactEntregas[Equipe_Entrega]))"
);
m_LeadTimePorEquipe.DisplayFolder = "07 - Operação";

// Lead Time por Canal
var m_LeadTimePorCanal = medidas.AddMeasure(
    "Lead Time por Canal",
    "CALCULATE([Lead Time Médio], ALLEXCEPT(FactEntregas, FactEntregas[Canal_Entrega]))"
);
m_LeadTimePorCanal.DisplayFolder = "07 - Operação";

// Produtividade por Equipe
var m_ProdutividadePorEquipe = medidas.AddMeasure(
    "Produtividade por Equipe",
    "CALCULATE([Entregas por Dia], ALLEXCEPT(FactEntregas, FactEntregas[Equipe_Entrega]))"
);
m_ProdutividadePorEquipe.DisplayFolder = "07 - Operação";

// Produtividade Mensal por Equipe
var m_ProdutividadeMensalPorEquipe = medidas.AddMeasure(
    "Produtividade Mensal por Equipe",
    "VAR DiasNoMes = CALCULATE(DISTINCTCOUNT(DimTempo[Data]), REMOVEFILTERS(FactEntregas)) VAR Prod = DIVIDE([Total Entregas], DiasNoMes) RETURN COALESCE(Prod, 0)"
);
m_ProdutividadeMensalPorEquipe.DisplayFolder = "07 - Operação";


// ==========================================================
// FIM
// ==========================================================