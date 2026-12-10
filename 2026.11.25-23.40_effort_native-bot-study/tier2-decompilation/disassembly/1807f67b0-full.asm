
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f67b0 <.text+0x7f57b0>:
   1807f67b0:	48 8b c4             	mov    rax,rsp
   1807f67b3:	55                   	push   rbp
   1807f67b4:	53                   	push   rbx
   1807f67b5:	41 57                	push   r15
   1807f67b7:	48 8d a8 28 fe ff ff 	lea    rbp,[rax-0x1d8]
   1807f67be:	48 81 ec c0 02 00 00 	sub    rsp,0x2c0
   1807f67c5:	66 0f 6f 05 e3 39 36 	movdqa xmm0,XMMWORD PTR [rip+0x23639e3]        # 0x182b5a1b0
   1807f67cc:	02 
   1807f67cd:	48 8d 54 24 70       	lea    rdx,[rsp+0x70]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f67d2 <.text+0x7f57d2>:
   1807f67d2:	48 89 70 10          	mov    QWORD PTR [rax+0x10],rsi
   1807f67d6:	45 33 ff             	xor    r15d,r15d
   1807f67d9:	48 89 78 18          	mov    QWORD PTR [rax+0x18],rdi
   1807f67dd:	48 8b f9             	mov    rdi,rcx
   1807f67e0:	4c 89 60 e0          	mov    QWORD PTR [rax-0x20],r12
   1807f67e4:	4c 89 70 d8          	mov    QWORD PTR [rax-0x28],r14
   1807f67e8:	0f 29 70 c8          	movaps XMMWORD PTR [rax-0x38],xmm6
   1807f67ec:	0f 29 78 b8          	movaps XMMWORD PTR [rax-0x48],xmm7
   1807f67f0:	44 0f 29 40 a8       	movaps XMMWORD PTR [rax-0x58],xmm8
   1807f67f5:	44 0f 29 48 98       	movaps XMMWORD PTR [rax-0x68],xmm9
   1807f67fa:	44 0f 29 50 88       	movaps XMMWORD PTR [rax-0x78],xmm10
   1807f67ff:	44 0f 29 a8 58 ff ff 	movaps XMMWORD PTR [rax-0xa8],xmm13
   1807f6806:	ff 
   1807f6807:	48 8b 81 20 03 00 00 	mov    rax,QWORD PTR [rcx+0x320]
   1807f680e:	48 81 c1 a8 17 00 00 	add    rcx,0x17a8
   1807f6815:	4c 89 7d 88          	mov    QWORD PTR [rbp-0x78],r15
   1807f6819:	4c 89 7d 90          	mov    QWORD PTR [rbp-0x70],r15
   1807f681d:	44 89 7d 80          	mov    DWORD PTR [rbp-0x80],r15d
   1807f6821:	f3 0f 10 b0 b0 0c 00 	movss  xmm6,DWORD PTR [rax+0xcb0]
   1807f6828:	00 
   1807f6829:	48 c7 45 20 08 00 00 	mov    QWORD PTR [rbp+0x20],0x8
   1807f6830:	00 
   1807f6831:	48 c7 45 28 10 00 00 	mov    QWORD PTR [rbp+0x28],0x10
   1807f6838:	00 
   1807f6839:	48 c7 45 30 00 02 00 	mov    QWORD PTR [rbp+0x30],0x200
   1807f6840:	00 
   1807f6841:	48 c7 45 38 00 04 00 	mov    QWORD PTR [rbp+0x38],0x400
   1807f6848:	00 
   1807f6849:	0f 11 45 40          	movups XMMWORD PTR [rbp+0x40],xmm0
   1807f684d:	e8 7e 75 dd 01       	call   0x1825cddd0
   1807f6852:	48 8b 8f 70 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1870]
   1807f6859:	48 8d 95 e0 01 00 00 	lea    rdx,[rbp+0x1e0]
   1807f6860:	e8 db b2 00 00       	call   0x180801b40
   1807f6865:	8b 85 e0 01 00 00    	mov    eax,DWORD PTR [rbp+0x1e0]
   1807f686b:	be ff ff ff ff       	mov    esi,0xffffffff
   1807f6870:	f3 44 0f 10 2d db 0a 	movss  xmm13,DWORD PTR [rip+0x21e0adb]        # 0x1829d7354
   1807f6877:	1e 02 
   1807f6879:	0f 57 ff             	xorps  xmm7,xmm7
   1807f687c:	3b c6                	cmp    eax,esi
   1807f687e:	0f 84 7a 01 00 00    	je     0x1807f69fe
   1807f6884:	4c 8b 0d c5 56 1d 03 	mov    r9,QWORD PTR [rip+0x31d56c5]        # 0x1839cbf50
   1807f688b:	4d 85 c9             	test   r9,r9
   1807f688e:	0f 84 6a 01 00 00    	je     0x1807f69fe
   1807f6894:	83 f8 fe             	cmp    eax,0xfffffffe
   1807f6897:	0f 84 61 01 00 00    	je     0x1807f69fe
   1807f689d:	8b d0                	mov    edx,eax
   1807f689f:	81 e2 ff 7f 00 00    	and    edx,0x7fff
   1807f68a5:	8b ca                	mov    ecx,edx
   1807f68a7:	48 c1 e9 09          	shr    rcx,0x9
   1807f68ab:	4d 8b 04 c9          	mov    r8,QWORD PTR [r9+rcx*8]
   1807f68af:	4d 85 c0             	test   r8,r8
   1807f68b2:	0f 84 46 01 00 00    	je     0x1807f69fe
   1807f68b8:	8b ca                	mov    ecx,edx
   1807f68ba:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   1807f68c0:	48 6b d1 70          	imul   rdx,rcx,0x70
   1807f68c4:	49 03 d0             	add    rdx,r8
   1807f68c7:	0f 84 31 01 00 00    	je     0x1807f69fe
   1807f68cd:	39 42 10             	cmp    DWORD PTR [rdx+0x10],eax
   1807f68d0:	0f 85 28 01 00 00    	jne    0x1807f69fe
   1807f68d6:	83 f8 fe             	cmp    eax,0xfffffffe
   1807f68d9:	74 27                	je     0x1807f6902
   1807f68db:	8b c8                	mov    ecx,eax
   1807f68dd:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   1807f68e3:	8b d1                	mov    edx,ecx
   1807f68e5:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   1807f68eb:	4c 6b c1 70          	imul   r8,rcx,0x70
   1807f68ef:	48 c1 ea 09          	shr    rdx,0x9
   1807f68f3:	4d 03 04 d1          	add    r8,QWORD PTR [r9+rdx*8]
   1807f68f7:	41 39 40 10          	cmp    DWORD PTR [r8+0x10],eax
   1807f68fb:	75 05                	jne    0x1807f6902
   1807f68fd:	49 8b 08             	mov    rcx,QWORD PTR [r8]
   1807f6900:	eb 03                	jmp    0x1807f6905
   1807f6902:	49 8b cf             	mov    rcx,r15
   1807f6905:	e8 86 62 62 00       	call   0x180e1cb90
   1807f690a:	48 8b cf             	mov    rcx,rdi
   1807f690d:	48 8b d8             	mov    rbx,rax
   1807f6910:	e8 7b 62 62 00       	call   0x180e1cb90
   1807f6915:	f3 44 0f 10 03       	movss  xmm8,DWORD PTR [rbx]
   1807f691a:	f3 44 0f 10 4b 04    	movss  xmm9,DWORD PTR [rbx+0x4]
   1807f6920:	f3 44 0f 10 53 08    	movss  xmm10,DWORD PTR [rbx+0x8]
   1807f6926:	f3 44 0f 5c 00       	subss  xmm8,DWORD PTR [rax]
   1807f692b:	f3 44 0f 5c 48 04    	subss  xmm9,DWORD PTR [rax+0x4]
   1807f6931:	f3 44 0f 5c 50 08    	subss  xmm10,DWORD PTR [rax+0x8]
   1807f6937:	41 0f 28 c0          	movaps xmm0,xmm8
   1807f693b:	41 0f 28 c8          	movaps xmm1,xmm8
   1807f693f:	41 0f 14 c1          	unpcklps xmm0,xmm9
   1807f6943:	41 0f 28 d1          	movaps xmm2,xmm9
   1807f6947:	f2 0f 11 44 24 50    	movsd  QWORD PTR [rsp+0x50],xmm0
   1807f694d:	41 0f 28 c2          	movaps xmm0,xmm10
   1807f6951:	f3 41 0f 59 c2       	mulss  xmm0,xmm10
   1807f6956:	f3 41 0f 59 d1       	mulss  xmm2,xmm9
   1807f695b:	f3 41 0f 59 c8       	mulss  xmm1,xmm8
   1807f6960:	f3 0f 58 d0          	addss  xmm2,xmm0
   1807f6964:	f3 44 0f 11 54 24 58 	movss  DWORD PTR [rsp+0x58],xmm10
   1807f696b:	0f 57 c0             	xorps  xmm0,xmm0
   1807f696e:	f3 0f 58 d1          	addss  xmm2,xmm1
   1807f6972:	0f 2e c2             	ucomiss xmm0,xmm2
   1807f6975:	77 09                	ja     0x1807f6980
   1807f6977:	0f 57 c0             	xorps  xmm0,xmm0
   1807f697a:	f3 0f 51 c2          	sqrtss xmm0,xmm2
   1807f697e:	eb 08                	jmp    0x1807f6988
   1807f6980:	0f 28 c2             	movaps xmm0,xmm2
   1807f6983:	e8 90 56 0e 02       	call   0x1828dc018
   1807f6988:	f3 0f 10 0d 5c 09 1e 	movss  xmm1,DWORD PTR [rip+0x21e095c]        # 0x1829d72ec
   1807f698f:	02 
   1807f6990:	0f 2f c8             	comiss xmm1,xmm0
   1807f6993:	77 38                	ja     0x1807f69cd
   1807f6995:	0f 2f 05 54 0a 1e 02 	comiss xmm0,DWORD PTR [rip+0x21e0a54]        # 0x1829d73f0
   1807f699c:	77 2f                	ja     0x1807f69cd
   1807f699e:	41 0f 28 cd          	movaps xmm1,xmm13
   1807f69a2:	f3 0f 5e c8          	divss  xmm1,xmm0
   1807f69a6:	0f 28 c1             	movaps xmm0,xmm1
   1807f69a9:	f3 44 0f 59 c1       	mulss  xmm8,xmm1
   1807f69ae:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   1807f69b3:	f3 41 0f 59 ca       	mulss  xmm1,xmm10
   1807f69b8:	f3 0f 11 44 24 54    	movss  DWORD PTR [rsp+0x54],xmm0
   1807f69be:	f3 44 0f 11 44 24 50 	movss  DWORD PTR [rsp+0x50],xmm8
   1807f69c5:	f3 0f 11 4c 24 58    	movss  DWORD PTR [rsp+0x58],xmm1
   1807f69cb:	eb 1d                	jmp    0x1807f69ea
   1807f69cd:	0f 2e c7             	ucomiss xmm0,xmm7
   1807f69d0:	7a 0e                	jp     0x1807f69e0
   1807f69d2:	75 0c                	jne    0x1807f69e0
   1807f69d4:	4c 89 7c 24 50       	mov    QWORD PTR [rsp+0x50],r15
   1807f69d9:	44 89 7c 24 58       	mov    DWORD PTR [rsp+0x58],r15d
   1807f69de:	eb 0a                	jmp    0x1807f69ea
   1807f69e0:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   1807f69e5:	e8 46 a7 dd 01       	call   0x1825d1130
   1807f69ea:	f2 0f 10 44 24 50    	movsd  xmm0,QWORD PTR [rsp+0x50]
   1807f69f0:	8b 44 24 58          	mov    eax,DWORD PTR [rsp+0x58]
   1807f69f4:	f2 0f 11 44 24 70    	movsd  QWORD PTR [rsp+0x70],xmm0
   1807f69fa:	89 44 24 78          	mov    DWORD PTR [rsp+0x78],eax
   1807f69fe:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1807f6a03:	48 8d 8f a8 17 00 00 	lea    rcx,[rdi+0x17a8]
   1807f6a0a:	e8 c1 73 dd 01       	call   0x1825cddd0
   1807f6a0f:	48 8d 8d 80 00 00 00 	lea    rcx,[rbp+0x80]
   1807f6a16:	e8 55 89 a5 ff       	call   0x18024f370
   1807f6a1b:	48 8d 4d 50          	lea    rcx,[rbp+0x50]
   1807f6a1f:	4c 89 bd a0 00 00 00 	mov    QWORD PTR [rbp+0xa0],r15
   1807f6a26:	4c 89 bd a8 00 00 00 	mov    QWORD PTR [rbp+0xa8],r15
   1807f6a2d:	4c 89 bd b0 00 00 00 	mov    QWORD PTR [rbp+0xb0],r15
   1807f6a34:	c7 85 c4 00 00 00 00 	mov    DWORD PTR [rbp+0xc4],0x7000000
   1807f6a3b:	00 00 07 
   1807f6a3e:	44 89 bd b8 00 00 00 	mov    DWORD PTR [rbp+0xb8],r15d
   1807f6a45:	89 b5 bc 00 00 00    	mov    DWORD PTR [rbp+0xbc],esi
   1807f6a4b:	44 89 bd c0 00 00 00 	mov    DWORD PTR [rbp+0xc0],r15d
   1807f6a52:	48 c7 85 00 01 00 00 	mov    QWORD PTR [rbp+0x100],0xffffffffffffffff
   1807f6a59:	ff ff ff ff 
   1807f6a5d:	e8 4e 54 e1 01       	call   0x18260beb0
   1807f6a62:	0f b6 45 09          	movzx  eax,BYTE PTR [rbp+0x9]
   1807f6a66:	4c 8d 25 13 2a 1d 02 	lea    r12,[rip+0x21d2a13]        # 0x1829c9480
   1807f6a6d:	48 8b 9f 68 18 00 00 	mov    rbx,QWORD PTR [rdi+0x1868]
   1807f6a74:	24 c9                	and    al,0xc9
   1807f6a76:	0c 49                	or     al,0x49
   1807f6a78:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
   1807f6a7b:	0f 57 c0             	xorps  xmm0,xmm0
   1807f6a7e:	88 45 09             	mov    BYTE PTR [rbp+0x9],al
   1807f6a81:	48 8b cb             	mov    rcx,rbx
   1807f6a84:	66 0f 7f 45 e0       	movdqa XMMWORD PTR [rbp-0x20],xmm0
   1807f6a89:	89 75 fc             	mov    DWORD PTR [rbp-0x4],esi
   1807f6a8c:	c7 45 02 00 00 ff ff 	mov    DWORD PTR [rbp+0x2],0xffff0000
   1807f6a93:	66 c7 45 06 00 0f    	mov    WORD PTR [rbp+0x6],0xf00
   1807f6a99:	4c 89 65 d0          	mov    QWORD PTR [rbp-0x30],r12
   1807f6a9d:	44 88 7d 10          	mov    BYTE PTR [rbp+0x10],r15b
   1807f6aa1:	c6 45 08 03          	mov    BYTE PTR [rbp+0x8],0x3
   1807f6aa5:	48 c7 45 d8 01 30 0c 	mov    QWORD PTR [rbp-0x28],0xc3001
   1807f6aac:	00 
   1807f6aad:	e8 be b4 45 01       	call   0x181c51f70
   1807f6ab2:	48 8b cb             	mov    rcx,rbx
   1807f6ab5:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
   1807f6ab8:	e8 13 7a 46 01       	call   0x181c5e4d0
   1807f6abd:	66 89 45 00          	mov    WORD PTR [rbp+0x0],ax
   1807f6ac1:	48 85 db             	test   rbx,rbx
   1807f6ac4:	0f 84 83 00 00 00    	je     0x1807f6b4d
   1807f6aca:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807f6acd:	48 8b cb             	mov    rcx,rbx
   1807f6ad0:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   1807f6ad6:	48 85 c0             	test   rax,rax
   1807f6ad9:	74 12                	je     0x1807f6aed
   1807f6adb:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1807f6ade:	48 8b cb             	mov    rcx,rbx
   1807f6ae1:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   1807f6ae7:	f6 40 5a 04          	test   BYTE PTR [rax+0x5a],0x4
   1807f6aeb:	75 60                	jne    0x1807f6b4d
   1807f6aed:	8b 8b ec 03 00 00    	mov    ecx,DWORD PTR [rbx+0x3ec]
   1807f6af3:	3b ce                	cmp    ecx,esi
   1807f6af5:	74 4c                	je     0x1807f6b43
   1807f6af7:	4c 8b 05 52 54 1d 03 	mov    r8,QWORD PTR [rip+0x31d5452]        # 0x1839cbf50
   1807f6afe:	4d 85 c0             	test   r8,r8
   1807f6b01:	74 40                	je     0x1807f6b43
   1807f6b03:	83 f9 fe             	cmp    ecx,0xfffffffe
   1807f6b06:	74 2e                	je     0x1807f6b36
   1807f6b08:	8b c1                	mov    eax,ecx
   1807f6b0a:	25 ff 7f 00 00       	and    eax,0x7fff
   1807f6b0f:	8b d0                	mov    edx,eax
   1807f6b11:	48 c1 e8 09          	shr    rax,0x9
   1807f6b15:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1807f6b19:	4d 85 c9             	test   r9,r9
   1807f6b1c:	74 18                	je     0x1807f6b36
   1807f6b1e:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1807f6b24:	48 6b c2 70          	imul   rax,rdx,0x70
   1807f6b28:	49 03 c1             	add    rax,r9
   1807f6b2b:	74 09                	je     0x1807f6b36
   1807f6b2d:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1807f6b30:	49 0f 45 c7          	cmovne rax,r15
   1807f6b34:	eb 03                	jmp    0x1807f6b39
   1807f6b36:	49 8b c7             	mov    rax,r15
   1807f6b39:	48 85 c0             	test   rax,rax
   1807f6b3c:	74 05                	je     0x1807f6b43
   1807f6b3e:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807f6b41:	eb 03                	jmp    0x1807f6b46
   1807f6b43:	49 8b cf             	mov    rcx,r15
   1807f6b46:	e8 25 b4 45 01       	call   0x181c51f70
   1807f6b4b:	8b f0                	mov    esi,eax
   1807f6b4d:	48 81 4d e0 00 00 0c 	or     QWORD PTR [rbp-0x20],0xc0000
   1807f6b54:	00 
   1807f6b55:	48 8d 5d 20          	lea    rbx,[rbp+0x20]
   1807f6b59:	f3 44 0f 10 05 ae 07 	movss  xmm8,DWORD PTR [rip+0x21e07ae]        # 0x1829d7310
   1807f6b60:	1e 02 
   1807f6b62:	48 b8 00 00 00 00 08 	movabs rax,0x800000000
   1807f6b69:	00 00 00 
   1807f6b6c:	48 09 45 e8          	or     QWORD PTR [rbp-0x18],rax
   1807f6b70:	41 be 04 00 00 00    	mov    r14d,0x4
   1807f6b76:	89 75 f8             	mov    DWORD PTR [rbp-0x8],esi
   1807f6b79:	48 8d 75 40          	lea    rsi,[rbp+0x40]
   1807f6b7d:	0f 1f 00             	nop    DWORD PTR [rax]
   1807f6b80:	f3 0f 10 06          	movss  xmm0,DWORD PTR [rsi]
   1807f6b84:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   1807f6b89:	f3 0f 58 87 ac 17 00 	addss  xmm0,DWORD PTR [rdi+0x17ac]
   1807f6b90:	00 
   1807f6b91:	48 8d 4d a8          	lea    rcx,[rbp-0x58]
   1807f6b95:	44 89 7d a8          	mov    DWORD PTR [rbp-0x58],r15d
   1807f6b99:	44 89 7d b0          	mov    DWORD PTR [rbp-0x50],r15d
   1807f6b9d:	f3 0f 11 45 ac       	movss  DWORD PTR [rbp-0x54],xmm0
   1807f6ba2:	e8 29 72 dd 01       	call   0x1825cddd0
   1807f6ba7:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   1807f6bae:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
   1807f6bb2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807f6bb5:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   1807f6bbb:	f3 0f 10 54 24 58    	movss  xmm2,DWORD PTR [rsp+0x58]
   1807f6bc1:	48 8d 55 98          	lea    rdx,[rbp-0x68]
   1807f6bc5:	f3 0f 10 4c 24 54    	movss  xmm1,DWORD PTR [rsp+0x54]
   1807f6bcb:	f3 0f 10 44 24 50    	movss  xmm0,DWORD PTR [rsp+0x50]
   1807f6bd1:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   1807f6bd8:	f3 0f 59 d6          	mulss  xmm2,xmm6
   1807f6bdc:	f3 0f 59 ce          	mulss  xmm1,xmm6
   1807f6be0:	f3 0f 58 50 08       	addss  xmm2,DWORD PTR [rax+0x8]
   1807f6be5:	f3 0f 59 c6          	mulss  xmm0,xmm6
   1807f6be9:	f3 0f 58 48 04       	addss  xmm1,DWORD PTR [rax+0x4]
   1807f6bee:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   1807f6bf2:	f3 0f 11 54 24 48    	movss  DWORD PTR [rsp+0x48],xmm2
   1807f6bf8:	f3 0f 11 4c 24 44    	movss  DWORD PTR [rsp+0x44],xmm1
   1807f6bfe:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   1807f6c04:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807f6c07:	ff 90 c8 02 00 00    	call   QWORD PTR [rax+0x2c8]
   1807f6c0d:	48 8d 4d 50          	lea    rcx,[rbp+0x50]
   1807f6c11:	48 8b d0             	mov    rdx,rax
   1807f6c14:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
   1807f6c19:	4c 8d 4d d0          	lea    r9,[rbp-0x30]
   1807f6c1d:	48 8b 0d ec 93 01 03 	mov    rcx,QWORD PTR [rip+0x30193ec]        # 0x183810010
   1807f6c24:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1807f6c29:	e8 b2 29 a5 ff       	call   0x1802495e0
   1807f6c2e:	48 8d 4d 50          	lea    rcx,[rbp+0x50]
   1807f6c32:	e8 69 7e a6 ff       	call   0x18025eaa0
   1807f6c37:	84 c0                	test   al,al
   1807f6c39:	75 63                	jne    0x1807f6c9e
   1807f6c3b:	f3 0f 10 54 24 64    	movss  xmm2,DWORD PTR [rsp+0x64]
   1807f6c41:	f3 0f 59 54 24 54    	mulss  xmm2,DWORD PTR [rsp+0x54]
   1807f6c47:	f3 0f 10 44 24 68    	movss  xmm0,DWORD PTR [rsp+0x68]
   1807f6c4d:	f3 0f 59 44 24 58    	mulss  xmm0,DWORD PTR [rsp+0x58]
   1807f6c53:	f3 0f 10 4c 24 60    	movss  xmm1,DWORD PTR [rsp+0x60]
   1807f6c59:	f3 0f 59 4c 24 50    	mulss  xmm1,DWORD PTR [rsp+0x50]
   1807f6c5f:	f3 0f 58 d0          	addss  xmm2,xmm0
   1807f6c63:	f3 0f 58 d1          	addss  xmm2,xmm1
   1807f6c67:	0f 2f fa             	comiss xmm7,xmm2
   1807f6c6a:	76 1e                	jbe    0x1807f6c8a
   1807f6c6c:	4c 8b c3             	mov    r8,rbx
   1807f6c6f:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   1807f6c73:	33 d2                	xor    edx,edx
   1807f6c75:	e8 36 dd 01 00       	call   0x1808149b0
   1807f6c7a:	4c 8b c3             	mov    r8,rbx
   1807f6c7d:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   1807f6c81:	33 d2                	xor    edx,edx
   1807f6c83:	e8 28 dd 01 00       	call   0x1808149b0
   1807f6c88:	eb 06                	jmp    0x1807f6c90
   1807f6c8a:	44 0f 2f c2          	comiss xmm8,xmm2
   1807f6c8e:	76 0e                	jbe    0x1807f6c9e
   1807f6c90:	4c 8b c3             	mov    r8,rbx
   1807f6c93:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   1807f6c97:	33 d2                	xor    edx,edx
   1807f6c99:	e8 12 dd 01 00       	call   0x1808149b0
   1807f6c9e:	48 83 c3 08          	add    rbx,0x8
   1807f6ca2:	48 83 c6 04          	add    rsi,0x4
   1807f6ca6:	49 83 ee 01          	sub    r14,0x1
   1807f6caa:	0f 85 d0 fe ff ff    	jne    0x1807f6b80
   1807f6cb0:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
   1807f6cb3:	4c 8b b4 24 b0 02 00 	mov    r14,QWORD PTR [rsp+0x2b0]
   1807f6cba:	00 
   1807f6cbb:	48 8b b4 24 e8 02 00 	mov    rsi,QWORD PTR [rsp+0x2e8]
   1807f6cc2:	00 
   1807f6cc3:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
   1807f6cc7:	85 d2                	test   edx,edx
   1807f6cc9:	0f 84 9d 03 00 00    	je     0x1807f706c

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f6ccf <.text+0x7f5ccf>:
   1807f6ccf:	ff ca                	dec    edx
   1807f6cd1:	33 c9                	xor    ecx,ecx
   1807f6cd3:	ff 15 4f c5 1a 02    	call   QWORD PTR [rip+0x21ac54f]        # 0x1829a3228
   1807f6cd9:	48 63 c8             	movsxd rcx,eax
   1807f6cdc:	48 8b 04 cb          	mov    rax,QWORD PTR [rbx+rcx*8]
   1807f6ce0:	48 b9 00 00 00 00 00 	movabs rcx,0x100000000000
   1807f6ce7:	10 00 00 
   1807f6cea:	48 09 8f 38 17 00 00 	or     QWORD PTR [rdi+0x1738],rcx
   1807f6cf1:	48 09 87 30 17 00 00 	or     QWORD PTR [rdi+0x1730],rax
   1807f6cf8:	4c 89 bf 24 17 00 00 	mov    QWORD PTR [rdi+0x1724],r15
   1807f6cff:	48 83 f8 08          	cmp    rax,0x8
   1807f6d03:	74 52                	je     0x1807f6d57
   1807f6d05:	48 83 f8 10          	cmp    rax,0x10
   1807f6d09:	74 38                	je     0x1807f6d43
   1807f6d0b:	0f 28 c7             	movaps xmm0,xmm7
   1807f6d0e:	48 3d 00 02 00 00    	cmp    rax,0x200
   1807f6d14:	74 21                	je     0x1807f6d37
   1807f6d16:	44 0f 28 ef          	movaps xmm13,xmm7
   1807f6d1a:	48 3d 00 04 00 00    	cmp    rax,0x400
   1807f6d20:	75 47                	jne    0x1807f6d69
   1807f6d22:	f3 44 0f 10 2d e1 06 	movss  xmm13,DWORD PTR [rip+0x21e06e1]        # 0x1829d740c
   1807f6d29:	1e 02 
   1807f6d2b:	c7 87 28 17 00 00 00 	mov    DWORD PTR [rdi+0x1728],0xbf800000
   1807f6d32:	00 80 bf 
   1807f6d35:	eb 32                	jmp    0x1807f6d69
   1807f6d37:	c7 87 28 17 00 00 00 	mov    DWORD PTR [rdi+0x1728],0x3f800000
   1807f6d3e:	00 80 3f 
   1807f6d41:	eb 26                	jmp    0x1807f6d69
   1807f6d43:	f3 0f 10 05 c1 06 1e 	movss  xmm0,DWORD PTR [rip+0x21e06c1]        # 0x1829d740c
   1807f6d4a:	02 
   1807f6d4b:	c7 87 24 17 00 00 00 	mov    DWORD PTR [rdi+0x1724],0xbf800000
   1807f6d52:	00 80 bf 
   1807f6d55:	eb 0e                	jmp    0x1807f6d65
   1807f6d57:	c7 87 24 17 00 00 00 	mov    DWORD PTR [rdi+0x1724],0x3f800000
   1807f6d5e:	00 80 3f 
   1807f6d61:	41 0f 28 c5          	movaps xmm0,xmm13
   1807f6d65:	44 0f 28 ef          	movaps xmm13,xmm7
   1807f6d69:	48 8b 05 30 ba 46 03 	mov    rax,QWORD PTR [rip+0x346ba30]        # 0x183c627a0
   1807f6d70:	44 38 78 58          	cmp    BYTE PTR [rax+0x58],r15b
   1807f6d74:	0f 84 f2 02 00 00    	je     0x1807f706c
   1807f6d7a:	f3 44 0f 10 4c 24 68 	movss  xmm9,DWORD PTR [rsp+0x68]
   1807f6d81:	48 8d 55 98          	lea    rdx,[rbp-0x68]
   1807f6d85:	f3 44 0f 10 54 24 60 	movss  xmm10,DWORD PTR [rsp+0x60]
   1807f6d8c:	48 8b cf             	mov    rcx,rdi
   1807f6d8f:	44 0f 57 2d 09 07 1e 	xorps  xmm13,XMMWORD PTR [rip+0x21e0709]        # 0x1829d74a0
   1807f6d96:	02 
   1807f6d97:	48 8b 07             	mov    rax,QWORD PTR [rdi]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f6d9a <.text+0x7f5d9a>:
   1807f6d9a:	44 0f 29 9c 24 50 02 	movaps XMMWORD PTR [rsp+0x250],xmm11
   1807f6da1:	00 00 
   1807f6da3:	44 0f 28 d8          	movaps xmm11,xmm0
   1807f6da7:	44 0f 29 a4 24 40 02 	movaps XMMWORD PTR [rsp+0x240],xmm12
   1807f6dae:	00 00 
   1807f6db0:	45 0f 28 e1          	movaps xmm12,xmm9
   1807f6db4:	44 0f 29 b4 24 20 02 	movaps XMMWORD PTR [rsp+0x220],xmm14
   1807f6dbb:	00 00 
   1807f6dbd:	45 0f 28 f2          	movaps xmm14,xmm10
   1807f6dc1:	44 0f 29 bc 24 10 02 	movaps XMMWORD PTR [rsp+0x210],xmm15
   1807f6dc8:	00 00 
   1807f6dca:	f3 44 0f 10 7c 24 64 	movss  xmm15,DWORD PTR [rsp+0x64]
   1807f6dd1:	41 0f 28 f7          	movaps xmm6,xmm15
   1807f6dd5:	f3 44 0f 11 ad e0 01 	movss  DWORD PTR [rbp+0x1e0],xmm13
   1807f6ddc:	00 00 
   1807f6dde:	45 0f 28 c7          	movaps xmm8,xmm15
   1807f6de2:	f3 0f 59 f7          	mulss  xmm6,xmm7
   1807f6de6:	f3 44 0f 59 c0       	mulss  xmm8,xmm0
   1807f6deb:	f3 44 0f 59 e7       	mulss  xmm12,xmm7
   1807f6df0:	f3 44 0f 59 f7       	mulss  xmm14,xmm7
   1807f6df5:	f3 45 0f 59 da       	mulss  xmm11,xmm10
   1807f6dfa:	f3 44 0f 59 c8       	mulss  xmm9,xmm0
   1807f6dff:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6e05:	f3 0f 10 3d 1f 73 2c 	movss  xmm7,DWORD PTR [rip+0x22c731f]        # 0x182abe12c
   1807f6e0c:	02 
   1807f6e0d:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
   1807f6e11:	f3 0f 10 54 24 68    	movss  xmm2,DWORD PTR [rsp+0x68]
   1807f6e17:	48 8b cf             	mov    rcx,rdi
   1807f6e1a:	f3 0f 10 4c 24 64    	movss  xmm1,DWORD PTR [rsp+0x64]
   1807f6e20:	f3 0f 10 44 24 60    	movss  xmm0,DWORD PTR [rsp+0x60]
   1807f6e26:	f3 0f 59 d7          	mulss  xmm2,xmm7
   1807f6e2a:	f3 0f 59 cf          	mulss  xmm1,xmm7
   1807f6e2e:	f3 0f 58 50 08       	addss  xmm2,DWORD PTR [rax+0x8]
   1807f6e33:	f3 0f 59 c7          	mulss  xmm0,xmm7
   1807f6e37:	f3 0f 58 48 04       	addss  xmm1,DWORD PTR [rax+0x4]
   1807f6e3c:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   1807f6e40:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1807f6e43:	f3 0f 11 54 24 48    	movss  DWORD PTR [rsp+0x48],xmm2
   1807f6e49:	f3 0f 11 4c 24 44    	movss  DWORD PTR [rsp+0x44],xmm1
   1807f6e4f:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   1807f6e55:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6e5b:	f3 44 0f 10 2d 1c 05 	movss  xmm13,DWORD PTR [rip+0x21e051c]        # 0x1829d7380
   1807f6e62:	1e 02 
   1807f6e64:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1807f6e69:	f3 44 0f 11 6c 24 38 	movss  DWORD PTR [rsp+0x38],xmm13
   1807f6e70:	45 33 c9             	xor    r9d,r9d
   1807f6e73:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   1807f6e78:	41 b8 ff 00 00 00    	mov    r8d,0xff
   1807f6e7e:	c7 44 24 28 64 00 00 	mov    DWORD PTR [rsp+0x28],0x64
   1807f6e85:	00 
   1807f6e86:	48 8b c8             	mov    rcx,rax
   1807f6e89:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   1807f6e8e:	e8 2d 5d 5b 01       	call   0x181dacbc0
   1807f6e93:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1807f6e96:	48 8d 55 98          	lea    rdx,[rbp-0x68]
   1807f6e9a:	48 8b cf             	mov    rcx,rdi
   1807f6e9d:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6ea3:	f3 0f 10 85 e0 01 00 	movss  xmm0,DWORD PTR [rbp+0x1e0]
   1807f6eaa:	00 
   1807f6eab:	f3 44 0f 5c f6       	subss  xmm14,xmm6
   1807f6eb0:	f3 45 0f 5c fc       	subss  xmm15,xmm12
   1807f6eb5:	41 0f 28 f4          	movaps xmm6,xmm12
   1807f6eb9:	f3 41 0f 5c f2       	subss  xmm6,xmm10
   1807f6ebe:	48 8b cf             	mov    rcx,rdi
   1807f6ec1:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
   1807f6ec5:	f3 44 0f 59 f0       	mulss  xmm14,xmm0
   1807f6eca:	f3 0f 59 f0          	mulss  xmm6,xmm0
   1807f6ece:	f3 44 0f 59 f8       	mulss  xmm15,xmm0
   1807f6ed3:	f3 45 0f 58 f1       	addss  xmm14,xmm9
   1807f6ed8:	f3 41 0f 58 f0       	addss  xmm6,xmm8
   1807f6edd:	f3 45 0f 58 fb       	addss  xmm15,xmm11
   1807f6ee2:	f3 44 0f 59 f7       	mulss  xmm14,xmm7
   1807f6ee7:	f3 0f 59 f7          	mulss  xmm6,xmm7
   1807f6eeb:	f3 44 0f 59 ff       	mulss  xmm15,xmm7
   1807f6ef0:	41 0f 28 d6          	movaps xmm2,xmm14
   1807f6ef4:	f3 0f 58 50 08       	addss  xmm2,DWORD PTR [rax+0x8]
   1807f6ef9:	0f 28 ce             	movaps xmm1,xmm6
   1807f6efc:	f3 0f 58 48 04       	addss  xmm1,DWORD PTR [rax+0x4]
   1807f6f01:	41 0f 28 c7          	movaps xmm0,xmm15
   1807f6f05:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   1807f6f09:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1807f6f0c:	f3 0f 11 54 24 48    	movss  DWORD PTR [rsp+0x48],xmm2
   1807f6f12:	f3 0f 11 4c 24 44    	movss  DWORD PTR [rsp+0x44],xmm1
   1807f6f18:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   1807f6f1e:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6f24:	f3 44 0f 11 6c 24 38 	movss  DWORD PTR [rsp+0x38],xmm13
   1807f6f2b:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1807f6f30:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f6f36:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   1807f6f3b:	45 8b c1             	mov    r8d,r9d
   1807f6f3e:	c7 44 24 28 64 00 00 	mov    DWORD PTR [rsp+0x28],0x64
   1807f6f45:	00 
   1807f6f46:	48 8b c8             	mov    rcx,rax
   1807f6f49:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   1807f6f4e:	e8 6d 5c 5b 01       	call   0x181dacbc0
   1807f6f53:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1807f6f56:	48 8d 55 98          	lea    rdx,[rbp-0x68]
   1807f6f5a:	48 8b cf             	mov    rcx,rdi
   1807f6f5d:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6f63:	f3 0f 10 15 3d 04 1e 	movss  xmm2,DWORD PTR [rip+0x21e043d]        # 0x1829d73a8
   1807f6f6a:	02 
   1807f6f6b:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
   1807f6f6f:	f3 0f 10 5c 24 78    	movss  xmm3,DWORD PTR [rsp+0x78]
   1807f6f75:	48 8b cf             	mov    rcx,rdi
   1807f6f78:	f3 0f 10 4c 24 74    	movss  xmm1,DWORD PTR [rsp+0x74]
   1807f6f7e:	f3 0f 10 44 24 70    	movss  xmm0,DWORD PTR [rsp+0x70]
   1807f6f84:	f3 0f 59 da          	mulss  xmm3,xmm2
   1807f6f88:	f3 0f 59 ca          	mulss  xmm1,xmm2
   1807f6f8c:	f3 0f 58 58 08       	addss  xmm3,DWORD PTR [rax+0x8]
   1807f6f91:	f3 0f 59 c2          	mulss  xmm0,xmm2
   1807f6f95:	f3 0f 58 48 04       	addss  xmm1,DWORD PTR [rax+0x4]
   1807f6f9a:	f3 0f 58 00          	addss  xmm0,DWORD PTR [rax]
   1807f6f9e:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1807f6fa1:	f3 0f 11 5c 24 48    	movss  DWORD PTR [rsp+0x48],xmm3
   1807f6fa7:	f3 0f 11 4c 24 44    	movss  DWORD PTR [rsp+0x44],xmm1
   1807f6fad:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   1807f6fb3:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6fb9:	f3 44 0f 11 6c 24 38 	movss  DWORD PTR [rsp+0x38],xmm13
   1807f6fc0:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1807f6fc5:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   1807f6fca:	48 8b c8             	mov    rcx,rax
   1807f6fcd:	c7 44 24 28 64 00 00 	mov    DWORD PTR [rsp+0x28],0x64
   1807f6fd4:	00 
   1807f6fd5:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f6fdb:	45 33 c0             	xor    r8d,r8d
   1807f6fde:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   1807f6fe3:	e8 d8 5b 5b 01       	call   0x181dacbc0
   1807f6fe8:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   1807f6feb:	48 8d 55 98          	lea    rdx,[rbp-0x68]
   1807f6fef:	48 8b cf             	mov    rcx,rdi
   1807f6ff2:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807f6ff8:	f3 0f 10 0d 10 31 36 	movss  xmm1,DWORD PTR [rip+0x2363110]        # 0x182b5a110
   1807f6fff:	02 
   1807f7000:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   1807f7005:	f3 44 0f 11 6c 24 30 	movss  DWORD PTR [rsp+0x30],xmm13
   1807f700c:	41 b9 ff 00 00 00    	mov    r9d,0xff
   1807f7012:	c6 44 24 28 01       	mov    BYTE PTR [rsp+0x28],0x1
   1807f7017:	45 8b c1             	mov    r8d,r9d
   1807f701a:	f3 44 0f 58 70 08    	addss  xmm14,DWORD PTR [rax+0x8]
   1807f7020:	f3 0f 58 70 04       	addss  xmm6,DWORD PTR [rax+0x4]
   1807f7025:	f3 44 0f 58 38       	addss  xmm15,DWORD PTR [rax]
   1807f702a:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   1807f702f:	f3 44 0f 11 74 24 48 	movss  DWORD PTR [rsp+0x48],xmm14
   1807f7036:	f3 0f 11 74 24 44    	movss  DWORD PTR [rsp+0x44],xmm6
   1807f703c:	f3 44 0f 11 7c 24 40 	movss  DWORD PTR [rsp+0x40],xmm15
   1807f7043:	e8 68 41 5c 01       	call   0x181dbb1b0
   1807f7048:	44 0f 28 bc 24 10 02 	movaps xmm15,XMMWORD PTR [rsp+0x210]
   1807f704f:	00 00 
   1807f7051:	44 0f 28 b4 24 20 02 	movaps xmm14,XMMWORD PTR [rsp+0x220]
   1807f7058:	00 00 
   1807f705a:	44 0f 28 a4 24 40 02 	movaps xmm12,XMMWORD PTR [rsp+0x240]
   1807f7061:	00 00 
   1807f7063:	44 0f 28 9c 24 50 02 	movaps xmm11,XMMWORD PTR [rsp+0x250]
   1807f706a:	00 00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f706c <.text+0x7f606c>:
   1807f706c:	f7 45 94 00 00 00 c0 	test   DWORD PTR [rbp-0x6c],0xc0000000
   1807f7073:	44 0f 28 ac 24 30 02 	movaps xmm13,XMMWORD PTR [rsp+0x230]
   1807f707a:	00 00 
   1807f707c:	44 0f 28 94 24 60 02 	movaps xmm10,XMMWORD PTR [rsp+0x260]
   1807f7083:	00 00 
   1807f7085:	44 0f 28 8c 24 70 02 	movaps xmm9,XMMWORD PTR [rsp+0x270]
   1807f708c:	00 00 
   1807f708e:	44 0f 28 84 24 80 02 	movaps xmm8,XMMWORD PTR [rsp+0x280]
   1807f7095:	00 00 
   1807f7097:	0f 28 bc 24 90 02 00 	movaps xmm7,XMMWORD PTR [rsp+0x290]
   1807f709e:	00 
   1807f709f:	0f 28 b4 24 a0 02 00 	movaps xmm6,XMMWORD PTR [rsp+0x2a0]
   1807f70a6:	00 
   1807f70a7:	c6 87 98 18 00 00 01 	mov    BYTE PTR [rdi+0x1898],0x1
   1807f70ae:	48 8b bc 24 f0 02 00 	mov    rdi,QWORD PTR [rsp+0x2f0]
   1807f70b5:	00 
   1807f70b6:	4c 89 65 d0          	mov    QWORD PTR [rbp-0x30],r12
   1807f70ba:	4c 8b a4 24 b8 02 00 	mov    r12,QWORD PTR [rsp+0x2b8]
   1807f70c1:	00 
   1807f70c2:	75 33                	jne    0x1807f70f7

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807f70c4 <.text+0x7f60c4>:
   1807f70c4:	48 85 db             	test   rbx,rbx
   1807f70c7:	74 2e                	je     0x1807f70f7
   1807f70c9:	48 8b 05 48 c4 1a 02 	mov    rax,QWORD PTR [rip+0x21ac448]        # 0x1829a3518
   1807f70d0:	48 8b d3             	mov    rdx,rbx
   1807f70d3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807f70d6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807f70d9:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807f70dc:	49 8b df             	mov    rbx,r15
   1807f70df:	48 85 db             	test   rbx,rbx
   1807f70e2:	74 13                	je     0x1807f70f7
   1807f70e4:	48 8b 05 2d c4 1a 02 	mov    rax,QWORD PTR [rip+0x21ac42d]        # 0x1829a3518
   1807f70eb:	48 8b d3             	mov    rdx,rbx
   1807f70ee:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807f70f1:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807f70f4:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807f70f7:	48 81 c4 c0 02 00 00 	add    rsp,0x2c0
   1807f70fe:	41 5f                	pop    r15
   1807f7100:	5b                   	pop    rbx
   1807f7101:	5d                   	pop    rbp
   1807f7102:	c3                   	ret
