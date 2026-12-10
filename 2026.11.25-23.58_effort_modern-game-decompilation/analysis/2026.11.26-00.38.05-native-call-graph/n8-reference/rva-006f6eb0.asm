
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806f6eb0 <.text+0x6f5eb0>:
   1806f6eb0:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   1806f6eb5:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   1806f6eba:	57                   	push   rdi
   1806f6ebb:	41 56                	push   r14
   1806f6ebd:	41 57                	push   r15
   1806f6ebf:	48 83 ec 30          	sub    rsp,0x30
   1806f6ec3:	4c 8b f2             	mov    r14,rdx
   1806f6ec6:	48 8b f9             	mov    rdi,rcx
   1806f6ec9:	48 8b 49 38          	mov    rcx,QWORD PTR [rcx+0x38]
   1806f6ecd:	48 ba 00 00 00 00 01 	movabs rdx,0x100000000
   1806f6ed4:	00 00 00 
   1806f6ed7:	49 8b f1             	mov    rsi,r9
   1806f6eda:	4d 8b f8             	mov    r15,r8
   1806f6edd:	e8 3e 8f 72 00       	call   0x180e1fe20
   1806f6ee2:	84 c0                	test   al,al
   1806f6ee4:	74 26                	je     0x1806f6f0c
   1806f6ee6:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1806f6ee9:	4c 8d 0d b6 a0 2c 02 	lea    r9,[rip+0x22ca0b6]        # 0x1829c0fa6
   1806f6ef0:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   1806f6ef4:	4c 8d 05 d5 95 42 02 	lea    r8,[rip+0x24295d5]        # 0x182b204d0
   1806f6efb:	48 85 c0             	test   rax,rax
   1806f6efe:	ba 01 00 00 00       	mov    edx,0x1
   1806f6f03:	4c 0f 45 c8          	cmovne r9,rax
   1806f6f07:	e8 64 b3 f2 ff       	call   0x180622270
   1806f6f0c:	48 8b 4f 60          	mov    rcx,QWORD PTR [rdi+0x60]
   1806f6f10:	48 8b 1e             	mov    rbx,QWORD PTR [rsi]
   1806f6f13:	48 85 c9             	test   rcx,rcx
   1806f6f16:	74 33                	je     0x1806f6f4b
   1806f6f18:	48 63 47 48          	movsxd rax,DWORD PTR [rdi+0x48]
   1806f6f1c:	85 c0                	test   eax,eax
   1806f6f1e:	78 2b                	js     0x1806f6f4b
   1806f6f20:	3b 41 10             	cmp    eax,DWORD PTR [rcx+0x10]
   1806f6f23:	7d 26                	jge    0x1806f6f4b
   1806f6f25:	48 8d 14 40          	lea    rdx,[rax+rax*2]
   1806f6f29:	48 c1 e2 04          	shl    rdx,0x4
   1806f6f2d:	48 03 51 08          	add    rdx,QWORD PTR [rcx+0x8]
   1806f6f31:	74 18                	je     0x1806f6f4b
   1806f6f33:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   1806f6f37:	41 b8 02 00 00 00    	mov    r8d,0x2
   1806f6f3d:	e8 ee 33 f1 ff       	call   0x18060a330
   1806f6f42:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   1806f6f46:	e8 d5 0a f1 ff       	call   0x180607a20
   1806f6f4b:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   1806f6f4f:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   1806f6f54:	41 b0 01             	mov    r8b,0x1
   1806f6f57:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806f6f5a:	48 89 5c 24 50       	mov    QWORD PTR [rsp+0x50],rbx
   1806f6f5f:	ff 90 b0 0c 00 00    	call   QWORD PTR [rax+0xcb0]
   1806f6f65:	48 8b 4f 38          	mov    rcx,QWORD PTR [rdi+0x38]
   1806f6f69:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806f6f6c:	ff 90 60 0d 00 00    	call   QWORD PTR [rax+0xd60]
   1806f6f72:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1806f6f75:	4c 8d 4c 24 50       	lea    r9,[rsp+0x50]
   1806f6f7a:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1806f6f7f:	4c 8d 44 24 60       	lea    r8,[rsp+0x60]
   1806f6f84:	49 8b 07             	mov    rax,QWORD PTR [r15]
   1806f6f87:	49 8b d6             	mov    rdx,r14
   1806f6f8a:	48 8b cf             	mov    rcx,rdi
   1806f6f8d:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   1806f6f92:	c6 44 24 20 00       	mov    BYTE PTR [rsp+0x20],0x0
   1806f6f97:	e8 24 86 ff ff       	call   0x1806ef5c0
   1806f6f9c:	48 8b 5c 24 58       	mov    rbx,QWORD PTR [rsp+0x58]
   1806f6fa1:	48 8b 74 24 68       	mov    rsi,QWORD PTR [rsp+0x68]
   1806f6fa6:	48 83 c4 30          	add    rsp,0x30
   1806f6faa:	41 5f                	pop    r15
   1806f6fac:	41 5e                	pop    r14
   1806f6fae:	5f                   	pop    rdi
   1806f6faf:	c3                   	ret
