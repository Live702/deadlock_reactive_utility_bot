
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

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082ee5a <.text+0x82de5a>:
   18082ee5a:	4c 89 a4 24 c0 00 00 	mov    QWORD PTR [rsp+0xc0],r12
   18082ee61:	00 
   18082ee62:	33 ff                	xor    edi,edi
   18082ee64:	4c 89 ac 24 b8 00 00 	mov    QWORD PTR [rsp+0xb8],r13
   18082ee6b:	00 
   18082ee6c:	8b df                	mov    ebx,edi
   18082ee6e:	4c 89 bc 24 b0 00 00 	mov    QWORD PTR [rsp+0xb0],r15
   18082ee75:	00 
   18082ee76:	44 8b ef             	mov    r13d,edi
   18082ee79:	44 0f 29 84 24 80 00 	movaps XMMWORD PTR [rsp+0x80],xmm8
   18082ee80:	00 00 
   18082ee82:	44 8b e7             	mov    r12d,edi
   18082ee85:	44 0f 29 4c 24 70    	movaps XMMWORD PTR [rsp+0x70],xmm9
   18082ee8b:	44 8b ff             	mov    r15d,edi
   18082ee8e:	f3 44 0f 10 0d 2d 85 	movss  xmm9,DWORD PTR [rip+0x21a852d]        # 0x1829d73c4
   18082ee95:	1a 02 
   18082ee97:	45 0f 57 c0          	xorps  xmm8,xmm8
   18082ee9b:	0f 29 b4 24 a0 00 00 	movaps XMMWORD PTR [rsp+0xa0],xmm6
   18082eea2:	00 
   18082eea3:	0f 29 bc 24 90 00 00 	movaps XMMWORD PTR [rsp+0x90],xmm7
   18082eeaa:	00 
   18082eeab:	48 89 7d d7          	mov    QWORD PTR [rbp-0x29],rdi
   18082eeaf:	48 89 7d df          	mov    QWORD PTR [rbp-0x21],rdi
   18082eeb3:	89 5d cf             	mov    DWORD PTR [rbp-0x31],ebx
   18082eeb6:	89 7d 77             	mov    DWORD PTR [rbp+0x77],edi
   18082eeb9:	0f 1f 80 00 00 00 00 	nop    DWORD PTR [rax+0x0]
   18082eec0:	41 0f b7 d7          	movzx  edx,r15w
   18082eec4:	48 8b ce             	mov    rcx,rsi
   18082eec7:	e8 b4 36 d1 ff       	call   0x180542580
   18082eecc:	48 8b f0             	mov    rsi,rax
   18082eecf:	48 85 c0             	test   rax,rax
   18082eed2:	0f 84 f3 04 00 00    	je     0x18082f3cb
   18082eed8:	48 8b 88 20 03 00 00 	mov    rcx,QWORD PTR [rax+0x320]
   18082eedf:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   18082eee2:	4c 8b 42 68          	mov    r8,QWORD PTR [rdx+0x68]
   18082eee6:	ba 24 00 00 00       	mov    edx,0x24
   18082eeeb:	41 ff d0             	call   r8
   18082eeee:	84 c0                	test   al,al
   18082eef0:	0f 85 d5 04 00 00    	jne    0x18082f3cb
   18082eef6:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082eef9:	48 8b ce             	mov    rcx,rsi
   18082eefc:	ff 90 58 09 00 00    	call   QWORD PTR [rax+0x958]
   18082ef02:	83 f8 01             	cmp    eax,0x1
   18082ef05:	0f 84 c0 04 00 00    	je     0x18082f3cb
   18082ef0b:	48 8b 0d f6 18 af 03 	mov    rcx,QWORD PTR [rip+0x3af18f6]        # 0x184320808
   18082ef12:	e8 a9 86 1f 00       	call   0x180a275c0
   18082ef17:	84 c0                	test   al,al
   18082ef19:	74 1a                	je     0x18082ef35
   18082ef1b:	48 8b 8e 20 03 00 00 	mov    rcx,QWORD PTR [rsi+0x320]
   18082ef22:	ba 2a 00 00 00       	mov    edx,0x2a
   18082ef27:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18082ef2a:	ff 50 68             	call   QWORD PTR [rax+0x68]
   18082ef2d:	84 c0                	test   al,al
   18082ef2f:	0f 85 96 04 00 00    	jne    0x18082f3cb
   18082ef35:	48 8b ce             	mov    rcx,rsi
   18082ef38:	e8 73 8c d2 ff       	call   0x180557bb0
   18082ef3d:	84 c0                	test   al,al
   18082ef3f:	0f 84 86 04 00 00    	je     0x18082f3cb
   18082ef45:	41 83 ff 03          	cmp    r15d,0x3
   18082ef49:	75 0a                	jne    0x18082ef55
   18082ef4b:	80 7d 6f 00          	cmp    BYTE PTR [rbp+0x6f],0x0
   18082ef4f:	0f 84 76 04 00 00    	je     0x18082f3cb
   18082ef55:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082ef58:	48 8b ce             	mov    rcx,rsi
   18082ef5b:	ff 90 48 09 00 00    	call   QWORD PTR [rax+0x948]
   18082ef61:	48 8b 16             	mov    rdx,QWORD PTR [rsi]
   18082ef64:	48 8b ce             	mov    rcx,rsi
   18082ef67:	8b d8                	mov    ebx,eax
   18082ef69:	ff 92 18 0a 00 00    	call   QWORD PTR [rdx+0xa18]
   18082ef6f:	49 8b ce             	mov    rcx,r14
   18082ef72:	8b f8                	mov    edi,eax
   18082ef74:	e8 57 0e dc ff       	call   0x1805efdd0
   18082ef79:	48 8b d0             	mov    rdx,rax
   18082ef7c:	48 8d 4d bf          	lea    rcx,[rbp-0x41]
   18082ef80:	45 33 c0             	xor    r8d,r8d
   18082ef83:	e8 68 85 41 00       	call   0x180c474f0
   18082ef88:	0f 28 f8             	movaps xmm7,xmm0
   18082ef8b:	41 0f 28 f0          	movaps xmm6,xmm8
   18082ef8f:	81 ff 00 01 00 00    	cmp    edi,0x100
   18082ef95:	75 0a                	jne    0x18082efa1
   18082ef97:	80 7d 6f 00          	cmp    BYTE PTR [rbp+0x6f],0x0
   18082ef9b:	0f 84 23 04 00 00    	je     0x18082f3c4
   18082efa1:	40 f6 c7 3f          	test   dil,0x3f
   18082efa5:	0f 85 c4 02 00 00    	jne    0x18082f26f
   18082efab:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082efae:	48 8d 55 7f          	lea    rdx,[rbp+0x7f]
   18082efb2:	48 8b ce             	mov    rcx,rsi
   18082efb5:	c7 45 7f 08 00 00 00 	mov    DWORD PTR [rbp+0x7f],0x8
   18082efbc:	ff 90 80 09 00 00    	call   QWORD PTR [rax+0x980]
   18082efc2:	84 c0                	test   al,al
   18082efc4:	0f 84 5c 02 00 00    	je     0x18082f226
   18082efca:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082efcd:	48 8b ce             	mov    rcx,rsi
   18082efd0:	ff 90 08 08 00 00    	call   QWORD PTR [rax+0x808]
   18082efd6:	41 0f 2f c0          	comiss xmm0,xmm8
   18082efda:	76 14                	jbe    0x18082eff0
   18082efdc:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082efdf:	48 8b ce             	mov    rcx,rsi
   18082efe2:	ff 90 08 08 00 00    	call   QWORD PTR [rax+0x808]
   18082efe8:	0f 28 f0             	movaps xmm6,xmm0
   18082efeb:	e9 d4 02 00 00       	jmp    0x18082f2c4
   18082eff0:	65 48 8b 0c 25 58 00 	mov    rcx,QWORD PTR gs:0x58
   18082eff7:	00 00 
   18082eff9:	4c 8b a6 20 03 00 00 	mov    r12,QWORD PTR [rsi+0x320]
   18082f000:	b8 48 4b 00 00       	mov    eax,0x4b48
   18082f005:	8b d8                	mov    ebx,eax
   18082f007:	44 8b f8             	mov    r15d,eax
   18082f00a:	8b 05 f0 cb d7 03    	mov    eax,DWORD PTR [rip+0x3d7cbf0]        # 0x1845abc00
   18082f010:	4c 8b 2c c1          	mov    r13,QWORD PTR [rcx+rax*8]
   18082f014:	42 8b 04 2b          	mov    eax,DWORD PTR [rbx+r13*1]
   18082f018:	39 05 62 cf 19 03    	cmp    DWORD PTR [rip+0x319cf62],eax        # 0x1839cbf80
   18082f01e:	4a 8d 3c 2b          	lea    rdi,[rbx+r13*1]
   18082f022:	7e 35                	jle    0x18082f059
   18082f024:	48 8d 0d 55 cf 19 03 	lea    rcx,[rip+0x319cf55]        # 0x1839cbf80
   18082f02b:	e8 8c e2 09 02       	call   0x1828cd2bc
   18082f030:	83 3d 49 cf 19 03 ff 	cmp    DWORD PTR [rip+0x319cf49],0xffffffff        # 0x1839cbf80
   18082f037:	75 20                	jne    0x18082f059
   18082f039:	48 8d 0d 10 b2 19 02 	lea    rcx,[rip+0x219b210]        # 0x1829ca250
   18082f040:	ff 15 9a 42 17 02    	call   QWORD PTR [rip+0x217429a]        # 0x1829a32e0
   18082f046:	48 8d 0d 33 cf 19 03 	lea    rcx,[rip+0x319cf33]        # 0x1839cbf80
   18082f04d:	48 89 05 24 cf 19 03 	mov    QWORD PTR [rip+0x319cf24],rax        # 0x1839cbf78
   18082f054:	e8 f7 e1 09 02       	call   0x1828cd250
   18082f059:	48 8b 05 18 cf 19 03 	mov    rax,QWORD PTR [rip+0x319cf18]        # 0x1839cbf78
   18082f060:	48 8d 55 97          	lea    rdx,[rbp-0x69]
   18082f064:	49 8b cc             	mov    rcx,r12
   18082f067:	48 89 45 97          	mov    QWORD PTR [rbp-0x69],rax
   18082f06b:	e8 30 f1 d1 ff       	call   0x18054e1a0
   18082f070:	84 c0                	test   al,al
   18082f072:	0f 84 8d 00 00 00    	je     0x18082f105
   18082f078:	48 8b 86 d0 04 00 00 	mov    rax,QWORD PTR [rsi+0x4d0]
   18082f07f:	4c 8b 60 60          	mov    r12,QWORD PTR [rax+0x60]
   18082f083:	8b 07                	mov    eax,DWORD PTR [rdi]
   18082f085:	39 05 f5 ce 19 03    	cmp    DWORD PTR [rip+0x319cef5],eax        # 0x1839cbf80
   18082f08b:	7e 35                	jle    0x18082f0c2
   18082f08d:	48 8d 0d ec ce 19 03 	lea    rcx,[rip+0x319ceec]        # 0x1839cbf80
   18082f094:	e8 23 e2 09 02       	call   0x1828cd2bc
   18082f099:	83 3d e0 ce 19 03 ff 	cmp    DWORD PTR [rip+0x319cee0],0xffffffff        # 0x1839cbf80
   18082f0a0:	75 20                	jne    0x18082f0c2
   18082f0a2:	48 8d 0d a7 b1 19 02 	lea    rcx,[rip+0x219b1a7]        # 0x1829ca250
   18082f0a9:	ff 15 31 42 17 02    	call   QWORD PTR [rip+0x2174231]        # 0x1829a32e0
   18082f0af:	48 8d 0d ca ce 19 03 	lea    rcx,[rip+0x319ceca]        # 0x1839cbf80
   18082f0b6:	48 89 05 bb ce 19 03 	mov    QWORD PTR [rip+0x319cebb],rax        # 0x1839cbf78
   18082f0bd:	e8 8e e1 09 02       	call   0x1828cd250
   18082f0c2:	48 8b 05 af ce 19 03 	mov    rax,QWORD PTR [rip+0x319ceaf]        # 0x1839cbf78
   18082f0c9:	48 8d 55 9f          	lea    rdx,[rbp-0x61]
   18082f0cd:	48 89 45 9f          	mov    QWORD PTR [rbp-0x61],rax
   18082f0d1:	48 8d 8e d0 04 00 00 	lea    rcx,[rsi+0x4d0]
   18082f0d8:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082f0df:	48 8b 98 98 4b 00 00 	mov    rbx,QWORD PTR [rax+0x4b98]
   18082f0e6:	41 ff d4             	call   r12
   18082f0e9:	44 8b 6d df          	mov    r13d,DWORD PTR [rbp-0x21]
   18082f0ed:	0f 28 f0             	movaps xmm6,xmm0
   18082f0f0:	f3 0f 59 b3 b0 00 00 	mulss  xmm6,DWORD PTR [rbx+0xb0]
   18082f0f7:	00 
   18082f0f8:	44 8b 65 e3          	mov    r12d,DWORD PTR [rbp-0x1d]
   18082f0fc:	44 8b 7d 77          	mov    r15d,DWORD PTR [rbp+0x77]
   18082f100:	e9 bf 01 00 00       	jmp    0x18082f2c4
   18082f105:	8b 07                	mov    eax,DWORD PTR [rdi]
   18082f107:	39 05 73 ce 19 03    	cmp    DWORD PTR [rip+0x319ce73],eax        # 0x1839cbf80
   18082f10d:	4c 8b a6 20 03 00 00 	mov    r12,QWORD PTR [rsi+0x320]
   18082f114:	7e 38                	jle    0x18082f14e
   18082f116:	48 8d 0d 63 ce 19 03 	lea    rcx,[rip+0x319ce63]        # 0x1839cbf80
   18082f11d:	e8 9a e1 09 02       	call   0x1828cd2bc
   18082f122:	83 3d 57 ce 19 03 ff 	cmp    DWORD PTR [rip+0x319ce57],0xffffffff        # 0x1839cbf80
   18082f129:	4c 8b fb             	mov    r15,rbx
   18082f12c:	75 20                	jne    0x18082f14e
   18082f12e:	48 8d 0d 1b b1 19 02 	lea    rcx,[rip+0x219b11b]        # 0x1829ca250
   18082f135:	ff 15 a5 41 17 02    	call   QWORD PTR [rip+0x21741a5]        # 0x1829a32e0
   18082f13b:	48 8d 0d 3e ce 19 03 	lea    rcx,[rip+0x319ce3e]        # 0x1839cbf80
   18082f142:	48 89 05 2f ce 19 03 	mov    QWORD PTR [rip+0x319ce2f],rax        # 0x1839cbf78
   18082f149:	e8 02 e1 09 02       	call   0x1828cd250
   18082f14e:	48 8b 05 23 ce 19 03 	mov    rax,QWORD PTR [rip+0x319ce23]        # 0x1839cbf78
   18082f155:	48 8d 55 a7          	lea    rdx,[rbp-0x59]
   18082f159:	49 8b cc             	mov    rcx,r12
   18082f15c:	48 89 45 a7          	mov    QWORD PTR [rbp-0x59],rax
   18082f160:	e8 fb f0 d1 ff       	call   0x18054e260
   18082f165:	84 c0                	test   al,al
   18082f167:	0f 84 92 00 00 00    	je     0x18082f1ff
   18082f16d:	48 8b 86 c8 04 00 00 	mov    rax,QWORD PTR [rsi+0x4c8]
   18082f174:	48 8b 38             	mov    rdi,QWORD PTR [rax]
   18082f177:	43 8b 04 2f          	mov    eax,DWORD PTR [r15+r13*1]
   18082f17b:	39 05 ff cd 19 03    	cmp    DWORD PTR [rip+0x319cdff],eax        # 0x1839cbf80
   18082f181:	7e 35                	jle    0x18082f1b8
   18082f183:	48 8d 0d f6 cd 19 03 	lea    rcx,[rip+0x319cdf6]        # 0x1839cbf80
   18082f18a:	e8 2d e1 09 02       	call   0x1828cd2bc
   18082f18f:	83 3d ea cd 19 03 ff 	cmp    DWORD PTR [rip+0x319cdea],0xffffffff        # 0x1839cbf80
   18082f196:	75 20                	jne    0x18082f1b8
   18082f198:	48 8d 0d b1 b0 19 02 	lea    rcx,[rip+0x219b0b1]        # 0x1829ca250
   18082f19f:	ff 15 3b 41 17 02    	call   QWORD PTR [rip+0x217413b]        # 0x1829a32e0
   18082f1a5:	48 8d 0d d4 cd 19 03 	lea    rcx,[rip+0x319cdd4]        # 0x1839cbf80
   18082f1ac:	48 89 05 c5 cd 19 03 	mov    QWORD PTR [rip+0x319cdc5],rax        # 0x1839cbf78
   18082f1b3:	e8 98 e0 09 02       	call   0x1828cd250
   18082f1b8:	48 8b 05 b9 cd 19 03 	mov    rax,QWORD PTR [rip+0x319cdb9]        # 0x1839cbf78
   18082f1bf:	48 8d 55 af          	lea    rdx,[rbp-0x51]
   18082f1c3:	48 8d 8e c8 04 00 00 	lea    rcx,[rsi+0x4c8]
   18082f1ca:	48 89 45 af          	mov    QWORD PTR [rbp-0x51],rax
   18082f1ce:	ff d7                	call   rdi
   18082f1d0:	49 8b 8e 70 18 00 00 	mov    rcx,QWORD PTR [r14+0x1870]
   18082f1d7:	44 8b 6d df          	mov    r13d,DWORD PTR [rbp-0x21]
   18082f1db:	44 8b 65 e3          	mov    r12d,DWORD PTR [rbp-0x1d]
   18082f1df:	44 8b 7d 77          	mov    r15d,DWORD PTR [rbp+0x77]
   18082f1e3:	48 8b 91 98 4b 00 00 	mov    rdx,QWORD PTR [rcx+0x4b98]
   18082f1ea:	f3 0f 10 b2 b0 00 00 	movss  xmm6,DWORD PTR [rdx+0xb0]
   18082f1f1:	00 
   18082f1f2:	f3 0f 59 b0 d8 00 00 	mulss  xmm6,DWORD PTR [rax+0xd8]
   18082f1f9:	00 
   18082f1fa:	e9 c5 00 00 00       	jmp    0x18082f2c4
   18082f1ff:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082f206:	44 8b 6d df          	mov    r13d,DWORD PTR [rbp-0x21]
   18082f20a:	44 8b 65 e3          	mov    r12d,DWORD PTR [rbp-0x1d]
   18082f20e:	44 8b 7d 77          	mov    r15d,DWORD PTR [rbp+0x77]
   18082f212:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18082f219:	f3 0f 10 b1 b4 00 00 	movss  xmm6,DWORD PTR [rcx+0xb4]
   18082f220:	00 
   18082f221:	e9 9e 00 00 00       	jmp    0x18082f2c4
   18082f226:	83 fb 03             	cmp    ebx,0x3
   18082f229:	76 09                	jbe    0x18082f234
   18082f22b:	83 fb 05             	cmp    ebx,0x5
   18082f22e:	0f 85 90 00 00 00    	jne    0x18082f2c4
   18082f234:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082f237:	48 8b ce             	mov    rcx,rsi
   18082f23a:	ff 90 08 08 00 00    	call   QWORD PTR [rax+0x808]
   18082f240:	41 0f 2f c0          	comiss xmm0,xmm8
   18082f244:	76 11                	jbe    0x18082f257
   18082f246:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082f249:	48 8b ce             	mov    rcx,rsi
   18082f24c:	ff 90 08 08 00 00    	call   QWORD PTR [rax+0x808]
   18082f252:	0f 28 f0             	movaps xmm6,xmm0
   18082f255:	eb 6d                	jmp    0x18082f2c4
   18082f257:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082f25e:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18082f265:	f3 0f 10 b1 b4 00 00 	movss  xmm6,DWORD PTR [rcx+0xb4]
   18082f26c:	00 
   18082f26d:	eb 55                	jmp    0x18082f2c4
   18082f26f:	49 8b 9e 68 18 00 00 	mov    rbx,QWORD PTR [r14+0x1868]
   18082f276:	48 8b cb             	mov    rcx,rbx
   18082f279:	e8 52 52 52 01       	call   0x181d544d0
   18082f27e:	48 8b cb             	mov    rcx,rbx
   18082f281:	66 0f 6e f0          	movd   xmm6,eax
   18082f285:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18082f288:	0f 5b f6             	cvtdq2ps xmm6,xmm6
   18082f28b:	f3 41 0f 59 f1       	mulss  xmm6,xmm9
   18082f290:	ff 90 a8 05 00 00    	call   QWORD PTR [rax+0x5a8]
   18082f296:	66 0f 6e c0          	movd   xmm0,eax
   18082f29a:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082f2a1:	0f 5b c0             	cvtdq2ps xmm0,xmm0
   18082f2a4:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18082f2ab:	f3 0f 5e f0          	divss  xmm6,xmm0
   18082f2af:	0f 2f b1 bc 00 00 00 	comiss xmm6,DWORD PTR [rcx+0xbc]
   18082f2b6:	0f 87 08 01 00 00    	ja     0x18082f3c4
   18082f2bc:	f3 0f 10 b1 b8 00 00 	movss  xmm6,DWORD PTR [rcx+0xb8]
   18082f2c3:	00 
   18082f2c4:	49 8b 86 70 18 00 00 	mov    rax,QWORD PTR [r14+0x1870]
   18082f2cb:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   18082f2d2:	f3 0f 59 b1 c4 00 00 	mulss  xmm6,DWORD PTR [rcx+0xc4]
   18082f2d9:	00 
   18082f2da:	0f 2f f7             	comiss xmm6,xmm7
   18082f2dd:	77 15                	ja     0x18082f2f4
   18082f2df:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   18082f2e2:	48 8b ce             	mov    rcx,rsi
   18082f2e5:	ff 90 48 09 00 00    	call   QWORD PTR [rax+0x948]
   18082f2eb:	83 f8 09             	cmp    eax,0x9
   18082f2ee:	0f 85 d0 00 00 00    	jne    0x18082f3c4
   18082f2f4:	48 63 5d cf          	movsxd rbx,DWORD PTR [rbp-0x31]
   18082f2f8:	4c 8b fb             	mov    r15,rbx
   18082f2fb:	41 3b dd             	cmp    ebx,r13d
   18082f2fe:	0f 85 ad 00 00 00    	jne    0x18082f3b1
   18082f304:	41 0f ba e4 1e       	bt     r12d,0x1e
   18082f309:	0f 82 a2 00 00 00    	jb     0x18082f3b1
   18082f30f:	41 81 fd fe ff ff 7f 	cmp    r13d,0x7ffffffe
   18082f316:	7e 0e                	jle    0x18082f326
   18082f318:	ba 01 00 00 00       	mov    edx,0x1
   18082f31d:	41 8b cd             	mov    ecx,r13d
   18082f320:	ff 15 0a 40 17 02    	call   QWORD PTR [rip+0x217400a]        # 0x1829a3330
   18082f326:	41 8b d4             	mov    edx,r12d
   18082f329:	41 8d 5d 01          	lea    ebx,[r13+0x1]
   18082f32d:	81 e2 ff ff ff 3f    	and    edx,0x3fffffff
   18082f333:	44 8b c3             	mov    r8d,ebx
   18082f336:	41 b9 08 00 00 00    	mov    r9d,0x8
   18082f33c:	41 8b cd             	mov    ecx,r13d
   18082f33f:	ff 15 fb 3f 17 02    	call   QWORD PTR [rip+0x2173ffb]        # 0x1829a3340
   18082f345:	8b f8                	mov    edi,eax
   18082f347:	3b c3                	cmp    eax,ebx
   18082f349:	7d 23                	jge    0x18082f36e
   18082f34b:	85 c0                	test   eax,eax
   18082f34d:	75 11                	jne    0x18082f360
   18082f34f:	83 fb ff             	cmp    ebx,0xffffffff
   18082f352:	7f 0c                	jg     0x18082f360
   18082f354:	bf ff ff ff ff       	mov    edi,0xffffffff
   18082f359:	eb 13                	jmp    0x18082f36e
   18082f35b:	0f 1f 44 00 00       	nop    DWORD PTR [rax+rax*1+0x0]
   18082f360:	8d 04 1f             	lea    eax,[rdi+rbx*1]
   18082f363:	99                   	cdq
   18082f364:	2b c2                	sub    eax,edx
   18082f366:	d1 f8                	sar    eax,1
   18082f368:	8b f8                	mov    edi,eax
   18082f36a:	3b c3                	cmp    eax,ebx
   18082f36c:	7c f2                	jl     0x18082f360
   18082f36e:	48 8b 4d d7          	mov    rcx,QWORD PTR [rbp-0x29]
   18082f372:	4d 63 cd             	movsxd r9,r13d
   18082f375:	49 c1 e1 03          	shl    r9,0x3
   18082f379:	4c 63 c7             	movsxd r8,edi
   18082f37c:	49 c1 e0 03          	shl    r8,0x3
   18082f380:	41 f7 c4 00 00 00 c0 	test   r12d,0xc0000000
   18082f387:	0f 94 c2             	sete   dl
   18082f38a:	ff 15 a8 3f 17 02    	call   QWORD PTR [rip+0x2173fa8]        # 0x1829a3338
   18082f390:	48 89 45 d7          	mov    QWORD PTR [rbp-0x29],rax
   18082f394:	41 f7 c4 00 00 00 c0 	test   r12d,0xc0000000
   18082f39b:	74 0b                	je     0x18082f3a8
   18082f39d:	41 81 e4 ff ff ff 3f 	and    r12d,0x3fffffff
   18082f3a4:	44 89 65 e3          	mov    DWORD PTR [rbp-0x1d],r12d
   18082f3a8:	8b 5d cf             	mov    ebx,DWORD PTR [rbp-0x31]
   18082f3ab:	44 8b ef             	mov    r13d,edi
   18082f3ae:	89 7d df             	mov    DWORD PTR [rbp-0x21],edi
   18082f3b1:	48 8b 7d d7          	mov    rdi,QWORD PTR [rbp-0x29]
   18082f3b5:	ff c3                	inc    ebx
   18082f3b7:	89 5d cf             	mov    DWORD PTR [rbp-0x31],ebx
   18082f3ba:	4a 89 34 ff          	mov    QWORD PTR [rdi+r15*8],rsi
   18082f3be:	44 8b 7d 77          	mov    r15d,DWORD PTR [rbp+0x77]
   18082f3c2:	eb 07                	jmp    0x18082f3cb
   18082f3c4:	8b 5d cf             	mov    ebx,DWORD PTR [rbp-0x31]
   18082f3c7:	48 8b 7d d7          	mov    rdi,QWORD PTR [rbp-0x29]
   18082f3cb:	48 8b 75 b7          	mov    rsi,QWORD PTR [rbp-0x49]
   18082f3cf:	41 ff c7             	inc    r15d
   18082f3d2:	44 89 7d 77          	mov    DWORD PTR [rbp+0x77],r15d
   18082f3d6:	41 83 ff 07          	cmp    r15d,0x7
   18082f3da:	0f 8e e0 fa ff ff    	jle    0x18082eec0
   18082f3e0:	44 0f 28 4c 24 70    	movaps xmm9,XMMWORD PTR [rsp+0x70]
   18082f3e6:	44 0f 28 84 24 80 00 	movaps xmm8,XMMWORD PTR [rsp+0x80]
   18082f3ed:	00 00 
   18082f3ef:	0f 28 bc 24 90 00 00 	movaps xmm7,XMMWORD PTR [rsp+0x90]
   18082f3f6:	00 
   18082f3f7:	0f 28 b4 24 a0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xa0]
   18082f3fe:	00 
   18082f3ff:	4c 8b bc 24 b0 00 00 	mov    r15,QWORD PTR [rsp+0xb0]
   18082f406:	00 
   18082f407:	4c 8b ac 24 b8 00 00 	mov    r13,QWORD PTR [rsp+0xb8]
   18082f40e:	00 
   18082f40f:	4c 8b a4 24 c0 00 00 	mov    r12,QWORD PTR [rsp+0xc0]
   18082f416:	00 
   18082f417:	85 db                	test   ebx,ebx
   18082f419:	7e 35                	jle    0x18082f450

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018082f41b <.text+0x82e41b>:
   18082f41b:	8d 53 ff             	lea    edx,[rbx-0x1]
   18082f41e:	33 c9                	xor    ecx,ecx
   18082f420:	ff 15 02 3e 17 02    	call   QWORD PTR [rip+0x2173e02]        # 0x1829a3228
   18082f426:	48 98                	cdqe
   18082f428:	b3 01                	mov    bl,0x1
   18082f42a:	48 8b 04 c7          	mov    rax,QWORD PTR [rdi+rax*8]
   18082f42e:	0f b7 88 44 06 00 00 	movzx  ecx,WORD PTR [rax+0x644]
   18082f435:	66 41 89 8e 90 18 00 	mov    WORD PTR [r14+0x1890],cx
   18082f43c:	00 
   18082f43d:	48 8d 4d cf          	lea    rcx,[rbp-0x31]
   18082f441:	41 c6 86 98 18 00 00 	mov    BYTE PTR [r14+0x1898],0x1
   18082f448:	01 
   18082f449:	e8 22 5e fa ff       	call   0x1807d5270
   18082f44e:	eb 0f                	jmp    0x18082f45f
   18082f450:	32 db                	xor    bl,bl
   18082f452:	48 8d 4d cf          	lea    rcx,[rbp-0x31]
   18082f456:	e8 15 5e fa ff       	call   0x1807d5270
   18082f45b:	eb 02                	jmp    0x18082f45f
   18082f45d:	b3 01                	mov    bl,0x1
   18082f45f:	48 8b 0d 9a e8 ab 03 	mov    rcx,QWORD PTR [rip+0x3abe89a]        # 0x1842edd00
   18082f466:	33 d2                	xor    edx,edx
   18082f468:	e8 53 87 ca 01       	call   0x1824d7bc0
   18082f46d:	48 8b bc 24 c8 00 00 	mov    rdi,QWORD PTR [rsp+0xc8]
   18082f474:	00 
   18082f475:	0f b6 c3             	movzx  eax,bl
   18082f478:	48 8b 9c 24 f0 00 00 	mov    rbx,QWORD PTR [rsp+0xf0]
   18082f47f:	00 
   18082f480:	48 8b b4 24 d0 00 00 	mov    rsi,QWORD PTR [rsp+0xd0]
   18082f487:	00 
   18082f488:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
   18082f48f:	41 5e                	pop    r14
   18082f491:	5d                   	pop    rbp
   18082f492:	c3                   	ret
