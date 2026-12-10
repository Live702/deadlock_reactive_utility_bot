
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082ec80 <.text+0x82dc80>:
   18082ec80:	40 55                	rex push rbp
   18082ec82:	41 56                	push   r14
   18082ec84:	48 8d 6c 24 b1       	lea    rbp,[rsp-0x4f]
   18082ec89:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
   18082ec90:	48 8b 05 d9 3b 43 03 	mov    rax,QWORD PTR [rip+0x3433bd9]        # 0x183c62870
   18082ec97:	4c 8b f1             	mov    r14,rcx
   18082ec9a:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18082ec9e:	74 0d                	je     0x18082ecad
   18082eca0:	32 c0                	xor    al,al
   18082eca2:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
   18082eca9:	41 5e                	pop    r14
   18082ecab:	5d                   	pop    rbp
   18082ecac:	c3                   	ret
   18082ecad:	48 8b 0d 4c f0 ab 03 	mov    rcx,QWORD PTR [rip+0x3abf04c]        # 0x1842edd00
   18082ecb4:	b2 01                	mov    dl,0x1
   18082ecb6:	48 89 9c 24 f0 00 00 	mov    QWORD PTR [rsp+0xf0],rbx
   18082ecbd:	00 
   18082ecbe:	48 89 b4 24 d0 00 00 	mov    QWORD PTR [rsp+0xd0],rsi
   18082ecc5:	00 
   18082ecc6:	48 89 bc 24 c8 00 00 	mov    QWORD PTR [rsp+0xc8],rdi
   18082eccd:	00 
   18082ecce:	e8 ed 8e ca 01       	call   0x1824d7bc0
   18082ecd3:	66 41 83 be 90 18 00 	cmp    WORD PTR [r14+0x1890],0xffff
   18082ecda:	00 ff 
   18082ecdc:	0f 85 7b 07 00 00    	jne    0x18082f45d
   18082ece2:	49 8b 56 10          	mov    rdx,QWORD PTR [r14+0x10]
   18082ece6:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082ecea:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082eced:	e8 2e f6 1d 00       	call   0x180a0e320
   18082ecf2:	49 8d be 80 18 00 00 	lea    rdi,[r14+0x1880]
   18082ecf9:	48 8b d7             	mov    rdx,rdi
   18082ecfc:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18082ed00:	e8 6b 33 a2 ff       	call   0x180252070
   18082ed05:	49 8b 86 20 03 00 00 	mov    rax,QWORD PTR [r14+0x320]
   18082ed0c:	f3 0f 10 88 b4 0c 00 	movss  xmm1,DWORD PTR [rax+0xcb4]
   18082ed13:	00 
   18082ed14:	0f 2f c8             	comiss xmm1,xmm0
   18082ed17:	0f 87 40 07 00 00    	ja     0x18082f45d
   18082ed1d:	49 8b 9e 68 18 00 00 	mov    rbx,QWORD PTR [r14+0x1868]
   18082ed24:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   18082ed2b:	74 28                	je     0x18082ed55
   18082ed2d:	48 8b cb             	mov    rcx,rbx
   18082ed30:	e8 ab 89 d2 ff       	call   0x1805576e0
   18082ed35:	84 c0                	test   al,al
   18082ed37:	0f 85 20 07 00 00    	jne    0x18082f45d
   18082ed3d:	48 8b cb             	mov    rcx,rbx
   18082ed40:	e8 ab 6e d1 ff       	call   0x180545bf0
   18082ed45:	48 85 c0             	test   rax,rax
   18082ed48:	0f 85 0f 07 00 00    	jne    0x18082f45d
   18082ed4e:	49 8d be 80 18 00 00 	lea    rdi,[r14+0x1880]
   18082ed55:	49 8b b6 68 18 00 00 	mov    rsi,QWORD PTR [r14+0x1868]
   18082ed5c:	48 81 c6 e0 10 00 00 	add    rsi,0x10e0
   18082ed63:	48 89 75 b7          	mov    QWORD PTR [rbp-0x49],rsi
   18082ed67:	75 07                	jne    0x18082ed70
   18082ed69:	32 db                	xor    bl,bl
   18082ed6b:	e9 ef 06 00 00       	jmp    0x18082f45f
   18082ed70:	48 8b 05 89 50 ff 02 	mov    rax,QWORD PTR [rip+0x2ff5089]        # 0x183823e00
   18082ed77:	f6 40 44 01          	test   BYTE PTR [rax+0x44],0x1
   18082ed7b:	75 ec                	jne    0x18082ed69
   18082ed7d:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082ed84:	48 8b d7             	mov    rdx,rdi
   18082ed87:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18082ed8e:	f3 0f 10 51 6c       	movss  xmm2,DWORD PTR [rcx+0x6c]
   18082ed93:	48 8d 4d 7f          	lea    rcx,[rbp+0x7f]
   18082ed97:	e8 e4 32 a2 ff       	call   0x180252080
   18082ed9c:	49 8b 56 10          	mov    rdx,QWORD PTR [r14+0x10]
   18082eda0:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   18082eda4:	48 8b d8             	mov    rbx,rax
   18082eda7:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18082edaa:	e8 71 f5 1d 00       	call   0x180a0e320
   18082edaf:	4c 8d 45 77          	lea    r8,[rbp+0x77]
   18082edb3:	48 8b cb             	mov    rcx,rbx
   18082edb6:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18082edba:	e8 01 4c a2 ff       	call   0x1802539c0
   18082edbf:	80 38 00             	cmp    BYTE PTR [rax],0x0
   18082edc2:	7f a5                	jg     0x18082ed69
   18082edc4:	49 8b ce             	mov    rcx,r14
   18082edc7:	e8 04 10 dc ff       	call   0x1805efdd0
   18082edcc:	48 85 c0             	test   rax,rax
   18082edcf:	74 1c                	je     0x18082eded
   18082edd1:	49 8b ce             	mov    rcx,r14
   18082edd4:	e8 f7 0f dc ff       	call   0x1805efdd0
   18082edd9:	48 8b c8             	mov    rcx,rax
   18082eddc:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   18082eddf:	ff 92 30 05 00 00    	call   QWORD PTR [rdx+0x530]
   18082ede5:	84 c0                	test   al,al
   18082ede7:	74 04                	je     0x18082eded
   18082ede9:	b3 01                	mov    bl,0x1
   18082edeb:	eb 02                	jmp    0x18082edef
   18082eded:	32 db                	xor    bl,bl
   18082edef:	49 8b ce             	mov    rcx,r14
   18082edf2:	e8 d9 0f dc ff       	call   0x1805efdd0
   18082edf7:	48 85 c0             	test   rax,rax
   18082edfa:	74 1c                	je     0x18082ee18
   18082edfc:	49 8b ce             	mov    rcx,r14
   18082edff:	e8 cc 0f dc ff       	call   0x1805efdd0
   18082ee04:	48 8b c8             	mov    rcx,rax
   18082ee07:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   18082ee0a:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   18082ee10:	c6 45 6f 01          	mov    BYTE PTR [rbp+0x6f],0x1
   18082ee14:	84 c0                	test   al,al
   18082ee16:	75 04                	jne    0x18082ee1c
   18082ee18:	c6 45 6f 00          	mov    BYTE PTR [rbp+0x6f],0x0
   18082ee1c:	84 db                	test   bl,bl
   18082ee1e:	0f 84 45 ff ff ff    	je     0x18082ed69
   18082ee24:	49 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [r14+0x1868]
   18082ee2b:	48 8d 55 bf          	lea    rdx,[rbp-0x41]
   18082ee2f:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082ee32:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   18082ee38:	49 8b ce             	mov    rcx,r14
   18082ee3b:	e8 90 0f dc ff       	call   0x1805efdd0
   18082ee40:	48 8b d0             	mov    rdx,rax
   18082ee43:	48 8d 4d bf          	lea    rcx,[rbp-0x41]
   18082ee47:	41 b8 04 00 00 00    	mov    r8d,0x4
   18082ee4d:	e8 ae a9 40 00       	call   0x180c39800
   18082ee52:	84 c0                	test   al,al
   18082ee54:	0f 84 0f ff ff ff    	je     0x18082ed69
