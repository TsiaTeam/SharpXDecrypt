# SharpXDecrypt

修改自：https://github.com/JDArmy/SharpXDecrypt

## 简介

Xshell全版本凭证一键恢复工具，针对Xshell全版本在本地保存的密码进行解密，包括最新的7系列版本！

> 修改了由用户输入 username 及 sid，适用于目标机器无.net环境的情况在攻击机运行

## 用法

1、session路径：E:\NetSarang Computer\xshell6\Xshell\Sessions\

2、拷贝session到攻击机 

3、目标机执行命令获取username及sid：whoami /user

4、./SharpXDecrypt_osx "./session"
