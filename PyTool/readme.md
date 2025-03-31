# PyTools

> pyhton 实现的工具脚本

## 功能

- [x] excel 转 json 工具

## How To Use

- 安装虚拟环境

```shell
pipevn install
```

- 将所有配置路径下的excel文件转化为可以直接序列化的json文件，并输出到指定路径

``` bash
pipenv run python excel_to_json_tool.py ./config/config.ini
```

- windows下可选，执行run.bat文件

```shell
.\run.bat
```

## 配置文件例子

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

## 规范

- 环境规范：python 虚拟环境文件不应该提交到git仓库中，应当在本地使用pipenv生成一份
