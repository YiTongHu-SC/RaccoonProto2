import os
import pandas as pd
import configparser
import argparse

# 将xlsx数据格式转化为json，用于Unity类的实体化

def convert_excel_to_json(config_path):
    config = configparser.ConfigParser()
    config.read(config_path, encoding="utf-8")

    #配置文件中采用相对路径，这里需要转换为绝对路径
    project_root = config.get("path", "project_root")
    # 确保 project_root 是绝对路径
    project_root = os.path.abspath(project_root)
    read_file_path = os.path.join(project_root, config.get("path", "read_file_dir"))
    out_file_path = os.path.join(project_root, config.get("path", "out_file_dir"))

    ignores = config.get("file", "ignores").split(",")
    filter_files = config.get("file", "filter_files").split(",")
    header = 0
    skip = [1]
    read_file_end = config.get("file", "read_file_end")
    out_file_end = config.get("file", "out_file_end")
    is_filter = eval(config.get("file", "is_filter").capitalize())

    for root, dirs, files in os.walk(read_file_path):
        for file in files:
            if file[0] == "~":
                continue
            if not file.endswith(read_file_end):
                continue
            if file in ignores:
                continue
            if is_filter:
                if file not in filter_files:
                    continue
            read_file_name = os.path.join(read_file_path, file)
            dtype_info = pd.read_excel(read_file_name, header=None, skiprows=1, nrows=1)
            dtype = {col: eval(dtype_info[i][0]) for i, col in enumerate(dtype_info)}
            df = pd.read_excel(
                read_file_name,
                sheet_name=0,
                header=header,
                skiprows=skip,
                dtype=dtype,
                na_filter=False,
            )
            json_str = df.to_json(orient="records", force_ascii=False, indent=4)
            class_name = file.removesuffix(read_file_end)
            json_str = "{" + '"' + class_name + '"' + ":" + json_str + "}"
            out_file_name = file.replace(".xlsx", out_file_end)
            out_file_name = os.path.join(out_file_path, out_file_name)
            with open(out_file_name, "w", encoding="utf-8") as json_file:
                json_file.write(json_str)
                print("convert " + read_file_name + " to " + out_file_name)

    print(" ")
    print("convert complete.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Convert Excel files to JSON format.")
    parser.add_argument("config_path", help="Path to the configuration file")
    args = parser.parse_args()
    print("python tool for converting xlsx to json.")
    convert_excel_to_json(args.config_path)
