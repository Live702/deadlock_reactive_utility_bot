
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d4d920 <.text+0xd4c920>:
   180d4d920:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180d4d925:	55                   	push   rbp
   180d4d926:	56                   	push   rsi
   180d4d927:	57                   	push   rdi
   180d4d928:	41 54                	push   r12
   180d4d92a:	41 55                	push   r13
   180d4d92c:	41 56                	push   r14
   180d4d92e:	41 57                	push   r15
   180d4d930:	48 83 ec 40          	sub    rsp,0x40
   180d4d934:	48 8b 41 38          	mov    rax,QWORD PTR [rcx+0x38]
   180d4d938:	48 8b e9             	mov    rbp,rcx
   180d4d93b:	48 63 da             	movsxd rbx,edx
   180d4d93e:	48 8d 8c 24 80 00 00 	lea    rcx,[rsp+0x80]
   180d4d945:	00 
   180d4d946:	4d 8b f0             	mov    r14,r8
   180d4d949:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   180d4d94d:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d4d950:	e8 cb 09 cc ff       	call   0x180a0e320
   180d4d955:	85 db                	test   ebx,ebx
   180d4d957:	0f 8e b2 01 00 00    	jle    0x180d4db0f
   180d4d95d:	4c 8b 0d ec e5 c7 02 	mov    r9,QWORD PTR [rip+0x2c7e5ec]        # 0x1839cbf50
   180d4d964:	4c 8d 2d 05 64 ed 01 	lea    r13,[rip+0x1ed6405]        # 0x182c23d70
   180d4d96b:	45 33 e4             	xor    r12d,r12d
   180d4d96e:	4c 8b fb             	mov    r15,rbx
   180d4d971:	41 8b f4             	mov    esi,r12d
   180d4d974:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   180d4d978:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   180d4d97f:	00 
   180d4d980:	41 8b 0c b6          	mov    ecx,DWORD PTR [r14+rsi*4]
   180d4d984:	83 f9 ff             	cmp    ecx,0xffffffff
   180d4d987:	0f 84 30 01 00 00    	je     0x180d4dabd
   180d4d98d:	4d 85 c9             	test   r9,r9
   180d4d990:	0f 84 27 01 00 00    	je     0x180d4dabd
   180d4d996:	83 f9 fe             	cmp    ecx,0xfffffffe
   180d4d999:	74 2e                	je     0x180d4d9c9
   180d4d99b:	8b c1                	mov    eax,ecx
   180d4d99d:	25 ff 7f 00 00       	and    eax,0x7fff
   180d4d9a2:	8b d0                	mov    edx,eax
   180d4d9a4:	48 c1 e8 09          	shr    rax,0x9
   180d4d9a8:	4d 8b 04 c1          	mov    r8,QWORD PTR [r9+rax*8]
   180d4d9ac:	4d 85 c0             	test   r8,r8
   180d4d9af:	74 18                	je     0x180d4d9c9
   180d4d9b1:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180d4d9b7:	48 6b c2 70          	imul   rax,rdx,0x70
   180d4d9bb:	49 03 c0             	add    rax,r8
   180d4d9be:	74 09                	je     0x180d4d9c9
   180d4d9c0:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180d4d9c3:	49 0f 45 c4          	cmovne rax,r12
   180d4d9c7:	eb 03                	jmp    0x180d4d9cc
   180d4d9c9:	49 8b c4             	mov    rax,r12
   180d4d9cc:	48 85 c0             	test   rax,rax
   180d4d9cf:	0f 84 e8 00 00 00    	je     0x180d4dabd
   180d4d9d5:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d4d9d8:	48 85 c9             	test   rcx,rcx
   180d4d9db:	0f 84 dc 00 00 00    	je     0x180d4dabd
   180d4d9e1:	48 8b 41 10          	mov    rax,QWORD PTR [rcx+0x10]
   180d4d9e5:	f3 0f 10 05 83 af c7 	movss  xmm0,DWORD PTR [rip+0x1c7af83]        # 0x1829c8970
   180d4d9ec:	01 
   180d4d9ed:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   180d4d9f2:	44 89 64 24 34       	mov    DWORD PTR [rsp+0x34],r12d
   180d4d9f7:	4c 89 6c 24 20       	mov    QWORD PTR [rsp+0x20],r13
   180d4d9fc:	f3 0f 11 44 24 30    	movss  DWORD PTR [rsp+0x30],xmm0
   180d4da02:	48 85 c0             	test   rax,rax
   180d4da05:	74 2e                	je     0x180d4da35
   180d4da07:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   180d4da0a:	b9 ff 7f 00 00       	mov    ecx,0x7fff
   180d4da0f:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   180d4da12:	44 8b c2             	mov    r8d,edx
   180d4da15:	83 e0 01             	and    eax,0x1
   180d4da18:	41 c1 e8 0f          	shr    r8d,0xf
   180d4da1c:	44 2b c0             	sub    r8d,eax
   180d4da1f:	8b c2                	mov    eax,edx
   180d4da21:	25 ff 7f 00 00       	and    eax,0x7fff
   180d4da26:	41 c1 e0 0f          	shl    r8d,0xf
   180d4da2a:	83 fa ff             	cmp    edx,0xffffffff
   180d4da2d:	0f 45 c8             	cmovne ecx,eax
   180d4da30:	44 0b c1             	or     r8d,ecx
   180d4da33:	eb 06                	jmp    0x180d4da3b
   180d4da35:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
   180d4da3b:	48 8d 7d 50          	lea    rdi,[rbp+0x50]
   180d4da3f:	44 89 44 24 28       	mov    DWORD PTR [rsp+0x28],r8d
   180d4da44:	44 38 67 20          	cmp    BYTE PTR [rdi+0x20],r12b
   180d4da48:	0f 85 81 00 00 00    	jne    0x180d4dacf
   180d4da4e:	8b 17                	mov    edx,DWORD PTR [rdi]
   180d4da50:	45 8b cc             	mov    r9d,r12d
   180d4da53:	83 ea 01             	sub    edx,0x1
   180d4da56:	78 30                	js     0x180d4da88
   180d4da58:	4c 8b 57 08          	mov    r10,QWORD PTR [rdi+0x8]
   180d4da5c:	0f 1f 40 00          	nop    DWORD PTR [rax+0x0]
   180d4da60:	42 8d 1c 0a          	lea    ebx,[rdx+r9*1]
   180d4da64:	d1 fb                	sar    ebx,1
   180d4da66:	48 63 c3             	movsxd rax,ebx
   180d4da69:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180d4da6d:	45 39 44 ca 08       	cmp    DWORD PTR [r10+rcx*8+0x8],r8d
   180d4da72:	74 26                	je     0x180d4da9a
   180d4da74:	73 06                	jae    0x180d4da7c
   180d4da76:	44 8d 4b 01          	lea    r9d,[rbx+0x1]
   180d4da7a:	eb 07                	jmp    0x180d4da83
   180d4da7c:	74 1c                	je     0x180d4da9a
   180d4da7e:	76 1a                	jbe    0x180d4da9a
   180d4da80:	8d 53 ff             	lea    edx,[rbx-0x1]
   180d4da83:	44 3b ca             	cmp    r9d,edx
   180d4da86:	7e d8                	jle    0x180d4da60
   180d4da88:	8d 5a 01             	lea    ebx,[rdx+0x1]
   180d4da8b:	48 8b cf             	mov    rcx,rdi
   180d4da8e:	8b d3                	mov    edx,ebx
   180d4da90:	4c 8d 44 24 20       	lea    r8,[rsp+0x20]
   180d4da95:	e8 66 c3 fe ff       	call   0x180d39e00
   180d4da9a:	f3 0f 10 84 24 80 00 	movss  xmm0,DWORD PTR [rsp+0x80]
   180d4daa1:	00 00 
   180d4daa3:	48 63 c3             	movsxd rax,ebx
   180d4daa6:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180d4daaa:	48 8b 45 58          	mov    rax,QWORD PTR [rbp+0x58]
   180d4daae:	f3 0f 11 44 c8 10    	movss  DWORD PTR [rax+rcx*8+0x10],xmm0
   180d4dab4:	4c 8b 0d 95 e4 c7 02 	mov    r9,QWORD PTR [rip+0x2c7e495]        # 0x1839cbf50
   180d4dabb:	eb 04                	jmp    0x180d4dac1
   180d4dabd:	48 8d 7d 50          	lea    rdi,[rbp+0x50]
   180d4dac1:	48 ff c6             	inc    rsi
   180d4dac4:	49 3b f7             	cmp    rsi,r15
   180d4dac7:	0f 8c b3 fe ff ff    	jl     0x180d4d980
   180d4dacd:	eb 44                	jmp    0x180d4db13
   180d4dacf:	48 8d 05 4a a1 e2 01 	lea    rax,[rip+0x1e2a14a]        # 0x182b77c20
   180d4dad6:	c7 44 24 38 dc 00 00 	mov    DWORD PTR [rsp+0x38],0xdc
   180d4dadd:	00 
   180d4dade:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180d4dae3:	48 8d 4c 24 20       	lea    rcx,[rsp+0x20]
   180d4dae8:	48 8d 05 31 87 ed 01 	lea    rax,[rip+0x1ed8731]        # 0x182c26220
   180d4daef:	c7 44 24 3c 16 00 00 	mov    DWORD PTR [rsp+0x3c],0x16
   180d4daf6:	00 
   180d4daf7:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180d4dafc:	48 8d 05 f5 a1 e2 01 	lea    rax,[rip+0x1e2a1f5]        # 0x182b77cf8
   180d4db03:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   180d4db08:	ff 15 ea 58 c5 01    	call   QWORD PTR [rip+0x1c558ea]        # 0x1829a33f8
   180d4db0e:	cc                   	int3
   180d4db0f:	48 8d 7d 50          	lea    rdi,[rbp+0x50]
   180d4db13:	80 7f 20 00          	cmp    BYTE PTR [rdi+0x20],0x0
   180d4db17:	74 65                	je     0x180d4db7e
   180d4db19:	48 63 07             	movsxd rax,DWORD PTR [rdi]
   180d4db1c:	c6 47 20 00          	mov    BYTE PTR [rdi+0x20],0x0
   180d4db20:	83 f8 01             	cmp    eax,0x1
   180d4db23:	7e 59                	jle    0x180d4db7e
   180d4db25:	48 8d 14 40          	lea    rdx,[rax+rax*2]
   180d4db29:	48 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],rdi
   180d4db2e:	4c 8d 0c d5 00 00 00 	lea    r9,[rdx*8+0x0]
   180d4db35:	00 
   180d4db36:	48 b8 ab aa aa aa aa 	movabs rax,0x2aaaaaaaaaaaaaab
   180d4db3d:	aa aa 2a 
   180d4db40:	49 f7 e9             	imul   r9
   180d4db43:	48 8d 8c 24 88 00 00 	lea    rcx,[rsp+0x88]
   180d4db4a:	00 
   180d4db4b:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   180d4db50:	4c 8b c2             	mov    r8,rdx
   180d4db53:	48 8b 4f 08          	mov    rcx,QWORD PTR [rdi+0x8]
   180d4db57:	0f 28 44 24 20       	movaps xmm0,XMMWORD PTR [rsp+0x20]
   180d4db5c:	49 c1 f8 02          	sar    r8,0x2
   180d4db60:	49 8b c0             	mov    rax,r8
   180d4db63:	66 0f 7f 44 24 20    	movdqa XMMWORD PTR [rsp+0x20],xmm0
   180d4db69:	48 c1 e8 3f          	shr    rax,0x3f
   180d4db6d:	4a 8d 14 09          	lea    rdx,[rcx+r9*1]
   180d4db71:	4c 03 c0             	add    r8,rax
   180d4db74:	4c 8d 4c 24 20       	lea    r9,[rsp+0x20]
   180d4db79:	e8 72 9a fd ff       	call   0x180d275f0
   180d4db7e:	48 8b 9c 24 90 00 00 	mov    rbx,QWORD PTR [rsp+0x90]
   180d4db85:	00 
   180d4db86:	48 83 c4 40          	add    rsp,0x40
   180d4db8a:	41 5f                	pop    r15
   180d4db8c:	41 5e                	pop    r14
   180d4db8e:	41 5d                	pop    r13
   180d4db90:	41 5c                	pop    r12
   180d4db92:	5f                   	pop    rdi
   180d4db93:	5e                   	pop    rsi
   180d4db94:	5d                   	pop    rbp
   180d4db95:	c3                   	ret
