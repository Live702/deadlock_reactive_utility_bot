
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180696770 <.text+0x695770>:
   180696770:	48 8b c4             	mov    rax,rsp
   180696773:	56                   	push   rsi
   180696774:	48 81 ec e0 00 00 00 	sub    rsp,0xe0
   18069677b:	48 89 58 10          	mov    QWORD PTR [rax+0x10],rbx
   18069677f:	49 8b f1             	mov    rsi,r9
   180696782:	48 89 68 18          	mov    QWORD PTR [rax+0x18],rbp
   180696786:	49 8b d8             	mov    rbx,r8
   180696789:	48 89 78 20          	mov    QWORD PTR [rax+0x20],rdi
   18069678d:	48 8b e9             	mov    rbp,rcx
   180696790:	48 8b fa             	mov    rdi,rdx
   180696793:	4c 89 70 f0          	mov    QWORD PTR [rax-0x10],r14
   180696797:	48 8b cf             	mov    rcx,rdi
   18069679a:	49 8b d0             	mov    rdx,r8
   18069679d:	e8 8e 8d fe ff       	call   0x18067f530
   1806967a2:	0f b7 83 58 02 00 00 	movzx  eax,WORD PTR [rbx+0x258]
   1806967a9:	48 8d 93 60 02 00 00 	lea    rdx,[rbx+0x260]
   1806967b0:	48 8d 8f 60 02 00 00 	lea    rcx,[rdi+0x260]
   1806967b7:	66 89 87 58 02 00 00 	mov    WORD PTR [rdi+0x258],ax
   1806967be:	e8 6d 8f fe ff       	call   0x18067f730
   1806967c3:	0f 10 83 28 04 00 00 	movups xmm0,XMMWORD PTR [rbx+0x428]
   1806967ca:	0f 11 87 28 04 00 00 	movups XMMWORD PTR [rdi+0x428],xmm0
   1806967d1:	0f 10 8b 38 04 00 00 	movups xmm1,XMMWORD PTR [rbx+0x438]
   1806967d8:	0f 11 8f 38 04 00 00 	movups XMMWORD PTR [rdi+0x438],xmm1
   1806967df:	80 bd 78 09 00 00 00 	cmp    BYTE PTR [rbp+0x978],0x0
   1806967e6:	74 40                	je     0x180696828
   1806967e8:	8b 8d 7c 09 00 00    	mov    ecx,DWORD PTR [rbp+0x97c]
   1806967ee:	0b 8f 70 01 00 00    	or     ecx,DWORD PTR [rdi+0x170]
   1806967f4:	8b c1                	mov    eax,ecx
   1806967f6:	89 8f 70 01 00 00    	mov    DWORD PTR [rdi+0x170],ecx
   1806967fc:	c1 e8 1b             	shr    eax,0x1b
   1806967ff:	a8 01                	test   al,0x1
   180696801:	74 0e                	je     0x180696811
   180696803:	81 e1 ff 7f fe ff    	and    ecx,0xfffe7fff
   180696809:	89 8f 70 01 00 00    	mov    DWORD PTR [rdi+0x170],ecx
   18069680f:	eb 17                	jmp    0x180696828
   180696811:	48 83 bd 00 05 00 00 	cmp    QWORD PTR [rbp+0x500],0x0
   180696818:	00 
   180696819:	75 0d                	jne    0x180696828
   18069681b:	0f ba e9 1d          	bts    ecx,0x1d
   18069681f:	89 8f 70 01 00 00    	mov    DWORD PTR [rdi+0x170],ecx
   180696825:	83 26 fe             	and    DWORD PTR [rsi],0xfffffffe
   180696828:	8b 8f 70 01 00 00    	mov    ecx,DWORD PTR [rdi+0x170]
   18069682e:	8b c1                	mov    eax,ecx
   180696830:	c1 e8 0d             	shr    eax,0xd
   180696833:	a8 01                	test   al,0x1
   180696835:	74 1a                	je     0x180696851
   180696837:	c1 e9 1e             	shr    ecx,0x1e
   18069683a:	f6 c1 01             	test   cl,0x1
   18069683d:	75 12                	jne    0x180696851
   18069683f:	48 8b 4d 38          	mov    rcx,QWORD PTR [rbp+0x38]
   180696843:	4c 8b c7             	mov    r8,rdi
   180696846:	33 d2                	xor    edx,edx
   180696848:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18069684b:	ff 90 f8 0d 00 00    	call   QWORD PTR [rax+0xdf8]
   180696851:	48 8b 45 48          	mov    rax,QWORD PTR [rbp+0x48]
   180696855:	48 8d 4d 48          	lea    rcx,[rbp+0x48]
   180696859:	ff 50 18             	call   QWORD PTR [rax+0x18]
   18069685c:	83 f8 02             	cmp    eax,0x2
   18069685f:	0f 84 dd 01 00 00    	je     0x180696a42
   180696865:	48 8b 45 38          	mov    rax,QWORD PTR [rbp+0x38]
   180696869:	8b 88 6c 0b 00 00    	mov    ecx,DWORD PTR [rax+0xb6c]
   18069686f:	48 8b 05 02 d1 ee 03 	mov    rax,QWORD PTR [rip+0x3eed102]        # 0x184583978
   180696876:	89 8c 24 f0 00 00 00 	mov    DWORD PTR [rsp+0xf0],ecx
   18069687d:	83 b8 bc 02 00 00 00 	cmp    DWORD PTR [rax+0x2bc],0x0
   180696884:	0f 84 b8 01 00 00    	je     0x180696a42
   18069688a:	48 8d 8f a0 01 00 00 	lea    rcx,[rdi+0x1a0]
   180696891:	48 8d 94 24 f0 00 00 	lea    rdx,[rsp+0xf0]
   180696898:	00 
   180696899:	e8 82 e9 ff ff       	call   0x180695220
   18069689e:	8b 8f 60 02 00 00    	mov    ecx,DWORD PTR [rdi+0x260]
   1806968a4:	83 e9 02             	sub    ecx,0x2
   1806968a7:	74 7c                	je     0x180696925
   1806968a9:	83 e9 01             	sub    ecx,0x1
   1806968ac:	74 5e                	je     0x18069690c
   1806968ae:	83 e9 02             	sub    ecx,0x2
   1806968b1:	74 40                	je     0x1806968f3
   1806968b3:	83 e9 01             	sub    ecx,0x1
   1806968b6:	74 22                	je     0x1806968da
   1806968b8:	83 f9 01             	cmp    ecx,0x1
   1806968bb:	0f 85 81 01 00 00    	jne    0x180696a42
   1806968c1:	48 8d 8f a8 03 00 00 	lea    rcx,[rdi+0x3a8]
   1806968c8:	48 8d 94 24 f0 00 00 	lea    rdx,[rsp+0xf0]
   1806968cf:	00 
   1806968d0:	e8 4b e9 ff ff       	call   0x180695220
   1806968d5:	e9 68 01 00 00       	jmp    0x180696a42
   1806968da:	48 8d 8f 58 03 00 00 	lea    rcx,[rdi+0x358]
   1806968e1:	48 8d 94 24 f0 00 00 	lea    rdx,[rsp+0xf0]
   1806968e8:	00 
   1806968e9:	e8 32 e9 ff ff       	call   0x180695220
   1806968ee:	e9 4f 01 00 00       	jmp    0x180696a42
   1806968f3:	48 8d 8f 08 03 00 00 	lea    rcx,[rdi+0x308]
   1806968fa:	48 8d 94 24 f0 00 00 	lea    rdx,[rsp+0xf0]
   180696901:	00 
   180696902:	e8 19 e9 ff ff       	call   0x180695220
   180696907:	e9 36 01 00 00       	jmp    0x180696a42
   18069690c:	48 8d 8f 80 02 00 00 	lea    rcx,[rdi+0x280]
   180696913:	48 8d 94 24 f0 00 00 	lea    rdx,[rsp+0xf0]
   18069691a:	00 
   18069691b:	e8 00 e9 ff ff       	call   0x180695220
   180696920:	e9 1d 01 00 00       	jmp    0x180696a42
   180696925:	48 8b 9f 10 04 00 00 	mov    rbx,QWORD PTR [rdi+0x410]
   18069692c:	48 63 87 08 04 00 00 	movsxd rax,DWORD PTR [rdi+0x408]
   180696933:	48 8d 0c c0          	lea    rcx,[rax+rax*8]
   180696937:	48 8d 2c cb          	lea    rbp,[rbx+rcx*8]
   18069693b:	48 3b dd             	cmp    rbx,rbp
   18069693e:	0f 84 fe 00 00 00    	je     0x180696a42
   180696944:	4c 89 bc 24 d0 00 00 	mov    QWORD PTR [rsp+0xd0],r15
   18069694b:	00 
   18069694c:	45 33 ff             	xor    r15d,r15d
   18069694f:	0f 29 b4 24 c0 00 00 	movaps XMMWORD PTR [rsp+0xc0],xmm6
   180696956:	00 
   180696957:	f3 0f 10 35 81 4c 36 	movss  xmm6,DWORD PTR [rip+0x2364c81]        # 0x1829fb5e0
   18069695e:	02 
   18069695f:	0f 29 bc 24 b0 00 00 	movaps XMMWORD PTR [rsp+0xb0],xmm7
   180696966:	00 
   180696967:	f3 0f 10 3d 11 54 49 	movss  xmm7,DWORD PTR [rip+0x2495411]        # 0x182b2bd80
   18069696e:	02 
   18069696f:	44 0f 29 84 24 a0 00 	movaps XMMWORD PTR [rsp+0xa0],xmm8
   180696976:	00 00 
   180696978:	f3 44 0f 10 05 bf 4c 	movss  xmm8,DWORD PTR [rip+0x2364cbf]        # 0x1829fb640
   18069697f:	36 02 
   180696981:	48 8b cb             	mov    rcx,rbx
   180696984:	e8 e7 30 98 01       	call   0x182019a70
   180696989:	84 c0                	test   al,al
   18069698b:	0f 84 83 00 00 00    	je     0x180696a14
   180696991:	44 38 7b 18          	cmp    BYTE PTR [rbx+0x18],r15b
   180696995:	75 7d                	jne    0x180696a14
   180696997:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   18069699c:	48 8b cb             	mov    rcx,rbx
   18069699f:	e8 9c e9 96 01       	call   0x182005340
   1806969a4:	f3 0f 10 15 d4 b5 22 	movss  xmm2,DWORD PTR [rip+0x322b5d4]        # 0x1838c1f80
   1806969ab:	03 
   1806969ac:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   1806969b1:	0f 28 ca             	movaps xmm1,xmm2
   1806969b4:	41 0f 28 d8          	movaps xmm3,xmm8
   1806969b8:	f3 0f 59 ce          	mulss  xmm1,xmm6
   1806969bc:	f3 0f 58 cf          	addss  xmm1,xmm7
   1806969c0:	e8 fb 4c f4 ff       	call   0x1805db6c0
   1806969c5:	48 8b 0d ac cf ee 03 	mov    rcx,QWORD PTR [rip+0x3eecfac]        # 0x184583978
   1806969cc:	4c 8d 84 24 f0 00 00 	lea    r8,[rsp+0xf0]
   1806969d3:	00 
   1806969d4:	45 33 c9             	xor    r9d,r9d
   1806969d7:	4c 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],r15
   1806969dc:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   1806969e1:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1806969e6:	e8 55 4b 03 02       	call   0x1826cb540
   1806969eb:	48 85 c0             	test   rax,rax
   1806969ee:	74 24                	je     0x180696a14
   1806969f0:	8b 4c 24 38          	mov    ecx,DWORD PTR [rsp+0x38]
   1806969f4:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1806969f9:	f2 0f 10 44 24 30    	movsd  xmm0,QWORD PTR [rsp+0x30]
   1806969ff:	4c 8b c0             	mov    r8,rax
   180696a02:	89 4c 24 48          	mov    DWORD PTR [rsp+0x48],ecx
   180696a06:	48 8b cb             	mov    rcx,rbx
   180696a09:	f2 0f 11 44 24 40    	movsd  QWORD PTR [rsp+0x40],xmm0
   180696a0f:	e8 fc af 99 01       	call   0x182031a10
   180696a14:	48 83 c3 48          	add    rbx,0x48
   180696a18:	48 3b dd             	cmp    rbx,rbp
   180696a1b:	0f 85 60 ff ff ff    	jne    0x180696981
   180696a21:	44 0f 28 84 24 a0 00 	movaps xmm8,XMMWORD PTR [rsp+0xa0]
   180696a28:	00 00 
   180696a2a:	0f 28 bc 24 b0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xb0]
   180696a31:	00 
   180696a32:	0f 28 b4 24 c0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xc0]
   180696a39:	00 
   180696a3a:	4c 8b bc 24 d0 00 00 	mov    r15,QWORD PTR [rsp+0xd0]
   180696a41:	00 
   180696a42:	83 26 fe             	and    DWORD PTR [rsi],0xfffffffe
   180696a45:	e8 56 e7 f5 ff       	call   0x1805f51a0
   180696a4a:	48 8b ac 24 00 01 00 	mov    rbp,QWORD PTR [rsp+0x100]
   180696a51:	00 
   180696a52:	48 8b 9c 24 f8 00 00 	mov    rbx,QWORD PTR [rsp+0xf8]
   180696a59:	00 
   180696a5a:	80 78 11 00          	cmp    BYTE PTR [rax+0x11],0x0
   180696a5e:	74 29                	je     0x180696a89
   180696a60:	48 8b 05 c1 a8 5a 03 	mov    rax,QWORD PTR [rip+0x35aa8c1]        # 0x183c41328
   180696a67:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   180696a6b:	74 1c                	je     0x180696a89
   180696a6d:	8b 87 60 02 00 00    	mov    eax,DWORD PTR [rdi+0x260]
   180696a73:	83 f8 03             	cmp    eax,0x3
   180696a76:	74 07                	je     0x180696a7f
   180696a78:	83 f8 08             	cmp    eax,0x8
   180696a7b:	75 0f                	jne    0x180696a8c
   180696a7d:	eb 0a                	jmp    0x180696a89
   180696a7f:	48 83 bf e8 02 00 00 	cmp    QWORD PTR [rdi+0x2e8],0x0
   180696a86:	00 
   180696a87:	74 03                	je     0x180696a8c
   180696a89:	83 26 fe             	and    DWORD PTR [rsi],0xfffffffe
   180696a8c:	48 83 bf 28 04 00 00 	cmp    QWORD PTR [rdi+0x428],0x0
   180696a93:	00 
   180696a94:	48 8b bc 24 08 01 00 	mov    rdi,QWORD PTR [rsp+0x108]
   180696a9b:	00 
   180696a9c:	4c 8b b4 24 d8 00 00 	mov    r14,QWORD PTR [rsp+0xd8]
   180696aa3:	00 
   180696aa4:	74 03                	je     0x180696aa9
   180696aa6:	83 26 fe             	and    DWORD PTR [rsi],0xfffffffe
   180696aa9:	48 81 c4 e0 00 00 00 	add    rsp,0xe0
   180696ab0:	5e                   	pop    rsi
   180696ab1:	c3                   	ret
