import os
import pandas as pd
import re

# ============================================================
# Supply Wave - Strategic Logistics Intelligence
# Script: Tratamento_Base.py
# Objetivo: Ler base bruta (RAW), tratar e exportar FACT e DIM
# ============================================================

BASE_DIR = r"C:\Users\Lucas\Documents\Curso Power Bi\Supply Wave"
RAW_DIR = os.path.join(BASE_DIR, "Data", "Raw")
REFINED_DIR = os.path.join(BASE_DIR, "Data", "Refined")
RAW_FILE = "dataset.xlsx"

# ============================================================
# 1. Carregar base bruta
# ============================================================

def carregar_base():
    caminho = os.path.join(RAW_DIR, RAW_FILE)
    df = pd.read_excel(caminho)
    print("Base carregada:", df.shape)
    return df

# ============================================================
# 2. Função para converter datas por extenso em português
# ============================================================

def converter_data_portugues(texto):
    """
    Converte datas no formato:
    'quarta-feira, 18 de dezembro de 2019'
    para datetime.
    """

    if pd.isna(texto):
        return pd.NaT

    # Remover o dia da semana + vírgula
    texto = re.sub(r"^[A-Za-zÀ-ÿ\-]+,\s*", "", texto)

    # Agora o texto fica assim:
    # '18 de dezembro de 2019'

    meses = {
        "janeiro": "01",
        "fevereiro": "02",
        "março": "03",
        "abril": "04",
        "maio": "05",
        "junho": "06",
        "julho": "07",
        "agosto": "08",
        "setembro": "09",
        "outubro": "10",
        "novembro": "11",
        "dezembro": "12"
    }

    partes = texto.split(" de ")
    if len(partes) != 3:
        return pd.NaT

    dia = partes[0]
    mes_nome = partes[1].lower()
    ano = partes[2]

    mes = meses.get(mes_nome, None)
    if mes is None:
        return pd.NaT

    data_formatada = f"{dia}/{mes}/{ano}"

    return pd.to_datetime(data_formatada, format="%d/%m/%Y", errors="coerce")

# ============================================================
# 3. Criar DIMs
# ============================================================

def criar_dim_tempo(df):
    datas = pd.concat([
        df["Data_Pedido"].apply(converter_data_portugues),
        df["Data_Entrega_Prevista"].apply(converter_data_portugues),
        df["Data_Entrega_Realizada"].apply(converter_data_portugues)
    ]).dropna().drop_duplicates()

    dim = pd.DataFrame({"Data": datas})
    dim["Ano"] = dim["Data"].dt.year
    dim["Mes"] = dim["Data"].dt.month
    dim["Dia"] = dim["Data"].dt.day
    dim["AnoMes"] = dim["Data"].dt.strftime("%Y-%m")

    dim = dim.sort_values("Data").reset_index(drop=True)
    print("DimTempo criada:", dim.shape)
    return dim

def criar_dim_cidade(df):
    return df[["ID_Cidade"]].drop_duplicates().reset_index(drop=True)

def criar_dim_canal(df):
    return df[["Canal_Entrega"]].drop_duplicates().reset_index(drop=True)

def criar_dim_equipe(df):
    return df[["Equipe_Entrega"]].drop_duplicates().reset_index(drop=True)

def criar_dim_cliente(df):
    return df[["ID_Cliente", "Cliente"]].drop_duplicates().reset_index(drop=True)

def criar_dim_vendedor(df):
    return df[["ID_Vendedor"]].drop_duplicates().reset_index(drop=True)

def criar_dim_status(df):
    return df[["Status_Entrega"]].drop_duplicates().reset_index(drop=True)

# ============================================================
# 4. Criar FACT
# ============================================================

def criar_fact(df):
    fact = df.copy()

    fact["Data_Pedido"] = fact["Data_Pedido"].apply(converter_data_portugues)
    fact["Data_Entrega_Prevista"] = fact["Data_Entrega_Prevista"].apply(converter_data_portugues)
    fact["Data_Entrega_Realizada"] = fact["Data_Entrega_Realizada"].apply(converter_data_portugues)

    fact["SK_Tempo_Pedido"] = fact["Data_Pedido"].astype("category").cat.codes
    fact["SK_Tempo_Previsto"] = fact["Data_Entrega_Prevista"].astype("category").cat.codes
    fact["SK_Tempo_Realizado"] = fact["Data_Entrega_Realizada"].astype("category").cat.codes

    fact["SK_Cidade"] = fact["ID_Cidade"].astype("category").cat.codes
    fact["SK_Canal"] = fact["Canal_Entrega"].astype("category").cat.codes
    fact["SK_Equipe"] = fact["Equipe_Entrega"].astype("category").cat.codes
    fact["SK_Cliente"] = fact["ID_Cliente"].astype("category").cat.codes
    fact["SK_Vendedor"] = fact["ID_Vendedor"].astype("category").cat.codes
    fact["SK_Status"] = fact["Status_Entrega"].astype("category").cat.codes

    print("FactEntregas criada:", fact.shape)
    return fact

# ============================================================
# 5. Exportar arquivos
# ============================================================

def exportar(df, nome):
    caminho = os.path.join(REFINED_DIR, nome + ".csv")
    df.to_csv(caminho, index=False, sep=";", encoding="utf-8-sig")
    print("Exportado:", caminho)

# ============================================================
# 6. Execução principal
# ============================================================

def main():
    os.makedirs(REFINED_DIR, exist_ok=True)

    df = carregar_base()

    exportar(criar_dim_tempo(df), "DimTempo")
    exportar(criar_dim_cidade(df), "DimCidade")
    exportar(criar_dim_canal(df), "DimCanal")
    exportar(criar_dim_equipe(df), "DimEquipeEntrega")
    exportar(criar_dim_cliente(df), "DimCliente")
    exportar(criar_dim_vendedor(df), "DimVendedor")
    exportar(criar_dim_status(df), "DimStatusEntrega")
    exportar(criar_fact(df), "FactEntregas")

    print("\nProcesso concluído com sucesso!")

if __name__ == "__main__":
    main()