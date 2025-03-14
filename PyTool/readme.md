# PyTools

> pyhton 实现的工具脚本

## 功能

- [x] excel 转 json 工具

## How To Use

- 将所有配置路径下的excel文件转化为可以直接序列化的json文件，并输出到指定路径

``` bash
python excel2json.py ./config/config.ini
```

- 配置文件例子

``` ini
[path]
project_root = ..\Assets\Resources\Data
read_file_dir = Excel
out_file_dir = GameSheets

[file]
read_file_end = .xlsx
out_file_end = .txt
ignores =  小浣熊-设计表.xlsx
is_filter = false
filter_files = BuildingParameters.xlsx
```
