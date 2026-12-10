
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3f920 <.text+0xd3e920>:
   180d3f920:	c6 41 78 00          	mov    BYTE PTR [rcx+0x78],0x0
   180d3f924:	c3                   	ret
   180d3f925:	cc                   	int3
   180d3f926:	cc                   	int3
   180d3f927:	cc                   	int3
   180d3f928:	cc                   	int3
   180d3f929:	cc                   	int3
   180d3f92a:	cc                   	int3
   180d3f92b:	cc                   	int3
   180d3f92c:	cc                   	int3
   180d3f92d:	cc                   	int3
   180d3f92e:	cc                   	int3
   180d3f92f:	cc                   	int3
   180d3f930:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180d3f935:	57                   	push   rdi
   180d3f936:	48 83 ec 30          	sub    rsp,0x30
   180d3f93a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d3f93d:	48 8b fa             	mov    rdi,rdx
   180d3f940:	48 8b d9             	mov    rbx,rcx
   180d3f943:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   180d3f949:	84 c0                	test   al,al
   180d3f94b:	0f 84 9f 00 00 00    	je     0x180d3f9f0
   180d3f951:	44 8b 47 04          	mov    r8d,DWORD PTR [rdi+0x4]
   180d3f955:	33 d2                	xor    edx,edx
   180d3f957:	41 83 f8 ff          	cmp    r8d,0xffffffff
   180d3f95b:	74 4d                	je     0x180d3f9aa
   180d3f95d:	4c                   	rex.WR
   180d3f95e:	8b                   	.byte 0x8b
   180d3f95f:	0d                   	.byte 0xd
