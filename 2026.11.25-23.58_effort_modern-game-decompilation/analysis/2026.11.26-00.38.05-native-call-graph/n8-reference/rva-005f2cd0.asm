
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805f2cd0 <.text+0x5f1cd0>:
   1805f2cd0:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   1805f2cd5:	56                   	push   rsi
   1805f2cd6:	57                   	push   rdi
   1805f2cd7:	41 56                	push   r14
   1805f2cd9:	48 83 ec 60          	sub    rsp,0x60
   1805f2cdd:	83 b9 40 0c 00 00 03 	cmp    DWORD PTR [rcx+0xc40],0x3
   1805f2ce4:	49 8b f9             	mov    rdi,r9
   1805f2ce7:	49 8b f0             	mov    rsi,r8
   1805f2cea:	4c 8b f2             	mov    r14,rdx
   1805f2ced:	48 8b d9             	mov    rbx,rcx
   1805f2cf0:	0f 85 f3 00 00 00    	jne    0x1805f2de9
   1805f2cf6:	48 8b 89 40 0d 00 00 	mov    rcx,QWORD PTR [rcx+0xd40]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805f2cfd <.text+0x5f1cfd>:
   1805f2cfd:	48 89 ac 24 88 00 00 	mov    QWORD PTR [rsp+0x88],rbp
   1805f2d04:	00 
   1805f2d05:	33 ed                	xor    ebp,ebp
   1805f2d07:	48 85 c9             	test   rcx,rcx
   1805f2d0a:	74 5e                	je     0x1805f2d6a
   1805f2d0c:	8b 49 48             	mov    ecx,DWORD PTR [rcx+0x48]
   1805f2d0f:	83 f9 ff             	cmp    ecx,0xffffffff
   1805f2d12:	74 4e                	je     0x1805f2d62
   1805f2d14:	48 8b 15 35 92 3d 03 	mov    rdx,QWORD PTR [rip+0x33d9235]        # 0x1839cbf50
   1805f2d1b:	48 85 d2             	test   rdx,rdx
   1805f2d1e:	74 42                	je     0x1805f2d62
   1805f2d20:	83 f9 fe             	cmp    ecx,0xfffffffe
   1805f2d23:	74 30                	je     0x1805f2d55
   1805f2d25:	8b c1                	mov    eax,ecx
   1805f2d27:	25 ff 7f 00 00       	and    eax,0x7fff
   1805f2d2c:	44 8b c0             	mov    r8d,eax
   1805f2d2f:	48 c1 e8 09          	shr    rax,0x9
   1805f2d33:	4c 8b 0c c2          	mov    r9,QWORD PTR [rdx+rax*8]
   1805f2d37:	4d 85 c9             	test   r9,r9
   1805f2d3a:	74 19                	je     0x1805f2d55
   1805f2d3c:	41 81 e0 ff 01 00 00 	and    r8d,0x1ff
   1805f2d43:	49 6b c0 70          	imul   rax,r8,0x70
   1805f2d47:	49 03 c1             	add    rax,r9
   1805f2d4a:	74 09                	je     0x1805f2d55
   1805f2d4c:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1805f2d4f:	48 0f 45 c5          	cmovne rax,rbp
   1805f2d53:	eb 03                	jmp    0x1805f2d58
   1805f2d55:	48 8b c5             	mov    rax,rbp
   1805f2d58:	48 85 c0             	test   rax,rax
   1805f2d5b:	74 05                	je     0x1805f2d62
   1805f2d5d:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1805f2d60:	eb 03                	jmp    0x1805f2d65
   1805f2d62:	48 8b cd             	mov    rcx,rbp
   1805f2d65:	48 85 c9             	test   rcx,rcx
   1805f2d68:	75 77                	jne    0x1805f2de1
   1805f2d6a:	48 8d 0d b7 2d 51 02 	lea    rcx,[rip+0x2512db7]        # 0x182b05b28
   1805f2d71:	ff 15 d9 05 3b 02    	call   QWORD PTR [rip+0x23b05d9]        # 0x1829a3350
   1805f2d77:	c7 83 44 0c 00 00 02 	mov    DWORD PTR [rbx+0xc44],0x2
   1805f2d7e:	00 00 00 
   1805f2d81:	8b 83 40 0c 00 00    	mov    eax,DWORD PTR [rbx+0xc40]
   1805f2d87:	83 f8 02             	cmp    eax,0x2
   1805f2d8a:	74 55                	je     0x1805f2de1
   1805f2d8c:	ba 02 00 00 00       	mov    edx,0x2
   1805f2d91:	48 8b cb             	mov    rcx,rbx
   1805f2d94:	83 f8 07             	cmp    eax,0x7
   1805f2d97:	75 43                	jne    0x1805f2ddc
   1805f2d99:	48 8d 05 30 15 51 02 	lea    rax,[rip+0x2511530]        # 0x182b042d0
   1805f2da0:	48 c7 44 24 28 23 0b 	mov    QWORD PTR [rsp+0x28],0xb23
   1805f2da7:	00 00 
   1805f2da9:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1805f2dae:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1805f2db3:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   1805f2db8:	48 8d 05 d1 16 51 02 	lea    rax,[rip+0x25116d1]        # 0x182b04490
   1805f2dbf:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1805f2dc4:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   1805f2dca:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   1805f2dd0:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   1805f2dd5:	e8 36 02 02 00       	call   0x180613010
   1805f2dda:	eb 05                	jmp    0x1805f2de1
   1805f2ddc:	e8 af 42 00 00       	call   0x1805f7090
   1805f2de1:	48 8b ac 24 88 00 00 	mov    rbp,QWORD PTR [rsp+0x88]
   1805f2de8:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805f2de9 <.text+0x5f1de9>:
   1805f2de9:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1805f2dec:	48 8b cb             	mov    rcx,rbx
   1805f2def:	ff 90 a0 0c 00 00    	call   QWORD PTR [rax+0xca0]
   1805f2df5:	4c 8b 03             	mov    r8,QWORD PTR [rbx]
   1805f2df8:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   1805f2dff:	00 
   1805f2e00:	48 8b cb             	mov    rcx,rbx
   1805f2e03:	84 c0                	test   al,al
   1805f2e05:	74 09                	je     0x1805f2e10
   1805f2e07:	41 ff 90 a8 0c 00 00 	call   QWORD PTR [r8+0xca8]
   1805f2e0e:	eb 07                	jmp    0x1805f2e17
   1805f2e10:	41 ff 90 48 0c 00 00 	call   QWORD PTR [r8+0xc48]
   1805f2e17:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1805f2e1a:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   1805f2e21:	00 
   1805f2e22:	4c 8b c6             	mov    r8,rsi
   1805f2e25:	48 89 07             	mov    QWORD PTR [rdi],rax
   1805f2e28:	48 8b cb             	mov    rcx,rbx
   1805f2e2b:	48 89 84 24 80 00 00 	mov    QWORD PTR [rsp+0x80],rax
   1805f2e32:	00 
   1805f2e33:	e8 58 ae 0f 00       	call   0x1806edc90
   1805f2e38:	48 8b 9c 24 90 00 00 	mov    rbx,QWORD PTR [rsp+0x90]
   1805f2e3f:	00 
   1805f2e40:	49 89 06             	mov    QWORD PTR [r14],rax
   1805f2e43:	48 83 c4 60          	add    rsp,0x60
   1805f2e47:	41 5e                	pop    r14
   1805f2e49:	5f                   	pop    rdi
   1805f2e4a:	5e                   	pop    rsi
   1805f2e4b:	c3                   	ret
