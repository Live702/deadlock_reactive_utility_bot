
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018067ef80 <.text+0x67df80>:
   18067ef80:	48 8d 05 61 a3 4a 02 	lea    rax,[rip+0x24aa361]        # 0x182b292e8
   18067ef87:	48 89 01             	mov    QWORD PTR [rcx],rax
   18067ef8a:	e9 71 04 00 00       	jmp    0x18067f400
   18067ef8f:	cc                   	int3
   18067ef90:	48 8b 49 10          	mov    rcx,QWORD PTR [rcx+0x10]
   18067ef94:	48 85 c9             	test   rcx,rcx
   18067ef97:	0f 85 73 5b 09 00    	jne    0x180714b10
   18067ef9d:	c3                   	ret
   18067ef9e:	cc                   	int3
   18067ef9f:	cc                   	int3
   18067efa0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   18067efa5:	48 89 6c 24 10       	mov    QWORD PTR [rsp+0x10],rbp
   18067efaa:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   18067efaf:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18067efb4:	41 56                	push   r14
   18067efb6:	48 83 ec 20          	sub    rsp,0x20
   18067efba:	48 8d 05 37 d9 4b 02 	lea    rax,[rip+0x24bd937]        # 0x182b3c8f8
   18067efc1:	33 ed                	xor    ebp,ebp
   18067efc3:	48 89 01             	mov    QWORD PTR [rcx],rax
   18067efc6:	48 8b d9             	mov    rbx,rcx
   18067efc9:	48 8d 05 e8 d9 4b 02 	lea    rax,[rip+0x24bd9e8]        # 0x182b3c9b8
   18067efd0:	8b fd                	mov    edi,ebp
   18067efd2:	48 89 41 48          	mov    QWORD PTR [rcx+0x48],rax
   18067efd6:	39 a9 08 05 00 00    	cmp    DWORD PTR [rcx+0x508],ebp
   18067efdc:	7e 2b                	jle    0x18067f009
   18067efde:	8b f5                	mov    esi,ebp
   18067efe0:	48 8b 83 10 05 00 00 	mov    rax,QWORD PTR [rbx+0x510]
   18067efe7:	48 8b 0c 06          	mov    rcx,QWORD PTR [rsi+rax*1]
   18067efeb:	48 85 c9             	test   rcx,rcx
   18067efee:	74 0b                	je     0x18067effb
   18067eff0:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18067eff3:	ba 01 00 00 00       	mov    edx,0x1
   18067eff8:	ff 50 20             	call   QWORD PTR [rax+0x20]
   18067effb:	ff c7                	inc    edi
   18067effd:	48                   	rex.W
   18067effe:	83                   	.byte 0x83
   18067efff:	c6                   	.byte 0xc6
