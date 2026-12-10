
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180609830 <.text+0x608830>:
   180609830:	4c 8b dc             	mov    r11,rsp
   180609833:	49 89 5b 10          	mov    QWORD PTR [r11+0x10],rbx
   180609837:	49 89 6b 18          	mov    QWORD PTR [r11+0x18],rbp
   18060983b:	49 89 73 20          	mov    QWORD PTR [r11+0x20],rsi
   18060983f:	57                   	push   rdi
   180609840:	41 56                	push   r14
   180609842:	41 57                	push   r15
   180609844:	48 83 ec 60          	sub    rsp,0x60
   180609848:	49 c7 43 b0 df 0b 00 	mov    QWORD PTR [r11-0x50],0xbdf
   18060984f:	00 
   180609850:	48 8d 05 79 aa 4f 02 	lea    rax,[rip+0x24faa79]        # 0x182b042d0
   180609857:	49 89 43 a8          	mov    QWORD PTR [r11-0x58],rax
   18060985b:	4d 8d 43 c8          	lea    r8,[r11-0x38]
   18060985f:	48 8d 05 8a ac 4f 02 	lea    rax,[rip+0x24fac8a]        # 0x182b044f0
   180609866:	4c 8b fa             	mov    r15,rdx
   180609869:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   18060986d:	48 8d 15 bc 55 0e 03 	lea    rdx,[rip+0x30e55bc]        # 0x1836eee30
   180609874:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   180609879:	4c 8b f1             	mov    r14,rcx
   18060987c:	33 ed                	xor    ebp,ebp
   18060987e:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   180609884:	48 8d 0d 7d ac 4f 02 	lea    rcx,[rip+0x24fac7d]        # 0x182b04508
   18060988b:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   180609890:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   180609896:	ff 15 74 99 39 02    	call   QWORD PTR [rip+0x2399974]        # 0x1829a3210
   18060989c:	41 c6 86 33 0d 00 00 	mov    BYTE PTR [r14+0xd33],0x1
   1806098a3:	01 
   1806098a4:	48 8b d8             	mov    rbx,rax
   1806098a7:	41 c6 86 31 0d 00 00 	mov    BYTE PTR [r14+0xd31],0x1
   1806098ae:	01 
   1806098af:	48 8b 05 4a a5 21 03 	mov    rax,QWORD PTR [rip+0x321a54a]        # 0x183823e00
   1806098b6:	8b 48 44             	mov    ecx,DWORD PTR [rax+0x44]
   1806098b9:	41 89 8e 38 0d 00 00 	mov    DWORD PTR [r14+0xd38],ecx
   1806098c0:	89 2d 02 10 5c 03    	mov    DWORD PTR [rip+0x35c1002],ebp        # 0x183bca8c8
   1806098c6:	0f 31                	rdtsc
   1806098c8:	48 c1 e2 20          	shl    rdx,0x20
   1806098cc:	48 0b c2             	or     rax,rdx
   1806098cf:	48 89 05 ea 0f 5c 03 	mov    QWORD PTR [rip+0x35c0fea],rax        # 0x183bca8c0
   1806098d6:	e8 85 97 fd ff       	call   0x1805e3060
   1806098db:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   1806098de:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   1806098e5:	00 
   1806098e6:	48 8b f8             	mov    rdi,rax
   1806098e9:	4c 8b 81 58 0d 00 00 	mov    r8,QWORD PTR [rcx+0xd58]
   1806098f0:	49 8b ce             	mov    rcx,r14
   1806098f3:	41 ff d0             	call   r8
   1806098f6:	4d 8d 86 58 0c 00 00 	lea    r8,[r14+0xc58]
   1806098fd:	49 8d 8e 58 0c 00 00 	lea    rcx,[r14+0xc58]
   180609904:	0f b7 10             	movzx  edx,WORD PTR [rax]
   180609907:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   18060990b:	48 8b 14 d0          	mov    rdx,QWORD PTR [rax+rdx*8]
   18060990f:	48 81 c2 a4 00 00 00 	add    rdx,0xa4
   180609916:	e8 a5 0c fd ff       	call   0x1805da5c0
   18060991b:	49 8d 96 a0 0c 00 00 	lea    rdx,[r14+0xca0]
   180609922:	4d 8d 86 58 0c 00 00 	lea    r8,[r14+0xc58]
   180609929:	49 8d 8e 58 0c 00 00 	lea    rcx,[r14+0xc58]
   180609930:	e8 fb fa ff ff       	call   0x180609430
   180609935:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609938:	49 8b ce             	mov    rcx,r14
   18060993b:	ff 90 e0 0b 00 00    	call   QWORD PTR [rax+0xbe0]
   180609941:	84 c0                	test   al,al
   180609943:	0f 84 6e 02 00 00    	je     0x180609bb7
   180609949:	41 0f b6 be 30 0d 00 	movzx  edi,BYTE PTR [r14+0xd30]
   180609950:	00 
   180609951:	48 8d 05 88 73 fd ff 	lea    rax,[rip+0xfffffffffffd7388]        # 0x1805e0ce0
   180609958:	41 88 ae 30 0d 00 00 	mov    BYTE PTR [r14+0xd30],bpl
   18060995f:	49 39 86 88 02 00 00 	cmp    QWORD PTR [r14+0x288],rax
   180609966:	74 16                	je     0x18060997e
   180609968:	41 83 be 48 0c 00 00 	cmp    DWORD PTR [r14+0xc48],0x7
   18060996f:	07 
   180609970:	74 0c                	je     0x18060997e
   180609972:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609975:	49 8b ce             	mov    rcx,r14
   180609978:	ff 90 e0 0c 00 00    	call   QWORD PTR [rax+0xce0]
   18060997e:	41 8b 86 68 03 00 00 	mov    eax,DWORD PTR [r14+0x368]
   180609985:	c1 e8 04             	shr    eax,0x4
   180609988:	a8 01                	test   al,0x1
   18060998a:	0f 84 98 00 00 00    	je     0x180609a28
   180609990:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609993:	49 8b ce             	mov    rcx,r14
   180609996:	ff 90 38 0d 00 00    	call   QWORD PTR [rax+0xd38]
   18060999c:	49 8b 8e 40 0d 00 00 	mov    rcx,QWORD PTR [r14+0xd40]
   1806099a3:	48 85 c9             	test   rcx,rcx
   1806099a6:	0f 84 65 01 00 00    	je     0x180609b11
   1806099ac:	8b 49 48             	mov    ecx,DWORD PTR [rcx+0x48]
   1806099af:	83 f9 ff             	cmp    ecx,0xffffffff
   1806099b2:	74 4a                	je     0x1806099fe
   1806099b4:	4c 8b 05 95 25 3c 03 	mov    r8,QWORD PTR [rip+0x33c2595]        # 0x1839cbf50
   1806099bb:	4d 85 c0             	test   r8,r8
   1806099be:	74 3e                	je     0x1806099fe
   1806099c0:	83 f9 fe             	cmp    ecx,0xfffffffe
   1806099c3:	74 2e                	je     0x1806099f3
   1806099c5:	8b c1                	mov    eax,ecx
   1806099c7:	25 ff 7f 00 00       	and    eax,0x7fff
   1806099cc:	8b d0                	mov    edx,eax
   1806099ce:	48 c1 e8 09          	shr    rax,0x9
   1806099d2:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1806099d6:	4d 85 c9             	test   r9,r9
   1806099d9:	74 18                	je     0x1806099f3
   1806099db:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1806099e1:	48 6b c2 70          	imul   rax,rdx,0x70
   1806099e5:	49 03 c1             	add    rax,r9
   1806099e8:	74 09                	je     0x1806099f3
   1806099ea:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1806099ed:	48 0f 45 c5          	cmovne rax,rbp
   1806099f1:	eb 03                	jmp    0x1806099f6
   1806099f3:	48 8b c5             	mov    rax,rbp
   1806099f6:	48 85 c0             	test   rax,rax
   1806099f9:	74 03                	je     0x1806099fe
   1806099fb:	48 8b 28             	mov    rbp,QWORD PTR [rax]
   1806099fe:	48 85 ed             	test   rbp,rbp
   180609a01:	0f 84 0a 01 00 00    	je     0x180609b11
   180609a07:	48 8d 15 22 ab 4f 02 	lea    rdx,[rip+0x24fab22]        # 0x182b04530
   180609a0e:	b9 02 00 00 00       	mov    ecx,0x2
   180609a13:	ff 15 af 96 39 02    	call   QWORD PTR [rip+0x23996af]        # 0x1829a30c8
   180609a19:	33 d2                	xor    edx,edx
   180609a1b:	49 8b ce             	mov    rcx,r14
   180609a1e:	e8 bd 8d 00 00       	call   0x1806127e0
   180609a23:	e9 e9 00 00 00       	jmp    0x180609b11
   180609a28:	40 84 ff             	test   dil,dil
   180609a2b:	75 3d                	jne    0x180609a6a
   180609a2d:	8b 15 29 12 5c 03    	mov    edx,DWORD PTR [rip+0x35c1229]        # 0x183bcac5c
   180609a33:	49 8b ce             	mov    rcx,r14
   180609a36:	e8 45 aa fe ff       	call   0x1805f4480
   180609a3b:	84 c0                	test   al,al
   180609a3d:	75 2b                	jne    0x180609a6a
   180609a3f:	41 83 be 40 0c 00 00 	cmp    DWORD PTR [r14+0xc40],0x3
   180609a46:	03 
   180609a47:	74 21                	je     0x180609a6a
   180609a49:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609a4c:	49 8b ce             	mov    rcx,r14
   180609a4f:	ff 90 f8 0b 00 00    	call   QWORD PTR [rax+0xbf8]
   180609a55:	84 c0                	test   al,al
   180609a57:	75 11                	jne    0x180609a6a
   180609a59:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609a5c:	49 8b ce             	mov    rcx,r14
   180609a5f:	ff 90 38 0d 00 00    	call   QWORD PTR [rax+0xd38]
   180609a65:	e9 a7 00 00 00       	jmp    0x180609b11
   180609a6a:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609a6d:	49 8b ce             	mov    rcx,r14
   180609a70:	ff 90 f0 0c 00 00    	call   QWORD PTR [rax+0xcf0]
   180609a76:	49 8b 8e 40 0d 00 00 	mov    rcx,QWORD PTR [r14+0xd40]
   180609a7d:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180609a80:	ff 90 d0 00 00 00    	call   QWORD PTR [rax+0xd0]
   180609a86:	33 d2                	xor    edx,edx
   180609a88:	49 8b ce             	mov    rcx,r14
   180609a8b:	e8 e0 7e fd ff       	call   0x1805e1970
   180609a90:	49 8b 8e 40 0d 00 00 	mov    rcx,QWORD PTR [r14+0xd40]
   180609a97:	48 85 c9             	test   rcx,rcx
   180609a9a:	74 66                	je     0x180609b02
   180609a9c:	8b 49 48             	mov    ecx,DWORD PTR [rcx+0x48]
   180609a9f:	83 f9 ff             	cmp    ecx,0xffffffff
   180609aa2:	74 4a                	je     0x180609aee
   180609aa4:	4c 8b 05 a5 24 3c 03 	mov    r8,QWORD PTR [rip+0x33c24a5]        # 0x1839cbf50
   180609aab:	4d 85 c0             	test   r8,r8
   180609aae:	74 3e                	je     0x180609aee
   180609ab0:	83 f9 fe             	cmp    ecx,0xfffffffe
   180609ab3:	74 2e                	je     0x180609ae3
   180609ab5:	8b c1                	mov    eax,ecx
   180609ab7:	25 ff 7f 00 00       	and    eax,0x7fff
   180609abc:	8b d0                	mov    edx,eax
   180609abe:	48 c1 e8 09          	shr    rax,0x9
   180609ac2:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180609ac6:	4d 85 c9             	test   r9,r9
   180609ac9:	74 18                	je     0x180609ae3
   180609acb:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180609ad1:	48 6b c2 70          	imul   rax,rdx,0x70
   180609ad5:	49 03 c1             	add    rax,r9
   180609ad8:	74 09                	je     0x180609ae3
   180609ada:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180609add:	48 0f 45 c5          	cmovne rax,rbp
   180609ae1:	eb 03                	jmp    0x180609ae6
   180609ae3:	48 8b c5             	mov    rax,rbp
   180609ae6:	48 85 c0             	test   rax,rax
   180609ae9:	74 03                	je     0x180609aee
   180609aeb:	48 8b 28             	mov    rbp,QWORD PTR [rax]
   180609aee:	48 85 ed             	test   rbp,rbp
   180609af1:	74 0f                	je     0x180609b02
   180609af3:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609af6:	49 8b d7             	mov    rdx,r15
   180609af9:	49 8b ce             	mov    rcx,r14
   180609afc:	ff 90 c8 0d 00 00    	call   QWORD PTR [rax+0xdc8]
   180609b02:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609b05:	49 8b d7             	mov    rdx,r15
   180609b08:	49 8b ce             	mov    rcx,r14
   180609b0b:	ff 90 00 0c 00 00    	call   QWORD PTR [rax+0xc00]
   180609b11:	41 c6 86 34 0d 00 00 	mov    BYTE PTR [r14+0xd34],0x1
   180609b18:	01 
   180609b19:	e8 42 95 fd ff       	call   0x1805e3060
   180609b1e:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   180609b21:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   180609b28:	00 
   180609b29:	48 8b f8             	mov    rdi,rax
   180609b2c:	4c 8b 81 58 0d 00 00 	mov    r8,QWORD PTR [rcx+0xd58]
   180609b33:	49 8b ce             	mov    rcx,r14
   180609b36:	41 ff d0             	call   r8
   180609b39:	49 8d 8e e8 0c 00 00 	lea    rcx,[r14+0xce8]
   180609b40:	4c 8b c1             	mov    r8,rcx
   180609b43:	0f b7 10             	movzx  edx,WORD PTR [rax]
   180609b46:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   180609b4a:	48 8b 14 d0          	mov    rdx,QWORD PTR [rax+rdx*8]
   180609b4e:	48 81 c2 a4 00 00 00 	add    rdx,0xa4
   180609b55:	e8 66 0a fd ff       	call   0x1805da5c0
   180609b5a:	e8 01 95 fd ff       	call   0x1805e3060
   180609b5f:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   180609b62:	48 8d 94 24 80 00 00 	lea    rdx,[rsp+0x80]
   180609b69:	00 
   180609b6a:	48 8b f8             	mov    rdi,rax
   180609b6d:	4c 8b 81 58 0d 00 00 	mov    r8,QWORD PTR [rcx+0xd58]
   180609b74:	49 8b ce             	mov    rcx,r14
   180609b77:	41 ff d0             	call   r8
   180609b7a:	49 8d 8e 0c 0d 00 00 	lea    rcx,[r14+0xd0c]
   180609b81:	4c 8b c1             	mov    r8,rcx
   180609b84:	0f b7 10             	movzx  edx,WORD PTR [rax]
   180609b87:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   180609b8b:	48 8b 14 d0          	mov    rdx,QWORD PTR [rax+rdx*8]
   180609b8f:	48 81 c2 a4 00 00 00 	add    rdx,0xa4
   180609b96:	e8 25 0a fd ff       	call   0x1805da5c0
   180609b9b:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180609b9e:	49 8b d7             	mov    rdx,r15
   180609ba1:	49 8b ce             	mov    rcx,r14
   180609ba4:	ff 90 08 0c 00 00    	call   QWORD PTR [rax+0xc08]
   180609baa:	41 c6 86 34 0d 00 00 	mov    BYTE PTR [r14+0xd34],0x0
   180609bb1:	00 
   180609bb2:	e9 bb 00 00 00       	jmp    0x180609c72
   180609bb7:	44 8b 0d 9e 10 5c 03 	mov    r9d,DWORD PTR [rip+0x35c109e]        # 0x183bcac5c
   180609bbe:	41 83 f9 ff          	cmp    r9d,0xffffffff
   180609bc2:	0f 84 aa 00 00 00    	je     0x180609c72
   180609bc8:	41 b8 01 00 00 00    	mov    r8d,0x1
   180609bce:	8b 05 84 10 5c 03    	mov    eax,DWORD PTR [rip+0x35c1084]        # 0x183bcac58
   180609bd4:	41 38 ae 34 0d 00 00 	cmp    BYTE PTR [r14+0xd34],bpl
   180609bdb:	74 4c                	je     0x180609c29
   180609bdd:	44 3b c8             	cmp    r9d,eax
   180609be0:	0f 84 8c 00 00 00    	je     0x180609c72
   180609be6:	41 0f b7 c9          	movzx  ecx,r9w
   180609bea:	8b c1                	mov    eax,ecx
   180609bec:	83 e1 1f             	and    ecx,0x1f
   180609bef:	48 c1 e8 05          	shr    rax,0x5
   180609bf3:	49 8d 14 86          	lea    rdx,[r14+rax*4]
   180609bf7:	41 8b c0             	mov    eax,r8d
   180609bfa:	d3 e0                	shl    eax,cl
   180609bfc:	f7 d0                	not    eax
   180609bfe:	21 82 e8 0c 00 00    	and    DWORD PTR [rdx+0xce8],eax
   180609c04:	8b 05 4e 10 5c 03    	mov    eax,DWORD PTR [rip+0x35c104e]        # 0x183bcac58
   180609c0a:	44 3b c8             	cmp    r9d,eax
   180609c0d:	74 63                	je     0x180609c72
   180609c0f:	41 0f b7 c9          	movzx  ecx,r9w
   180609c13:	8b c1                	mov    eax,ecx
   180609c15:	83 e1 1f             	and    ecx,0x1f
   180609c18:	48 c1 e8 05          	shr    rax,0x5
   180609c1c:	41 d3 e0             	shl    r8d,cl
   180609c1f:	45 09 84 86 0c 0d 00 	or     DWORD PTR [r14+rax*4+0xd0c],r8d
   180609c26:	00 
   180609c27:	eb 49                	jmp    0x180609c72
   180609c29:	44 3b c8             	cmp    r9d,eax
   180609c2c:	74 44                	je     0x180609c72
   180609c2e:	41 0f b7 c9          	movzx  ecx,r9w
   180609c32:	8b c1                	mov    eax,ecx
   180609c34:	83 e1 1f             	and    ecx,0x1f
   180609c37:	48 c1 e8 05          	shr    rax,0x5
   180609c3b:	49 8d 14 86          	lea    rdx,[r14+rax*4]
   180609c3f:	41 8b c0             	mov    eax,r8d
   180609c42:	d3 e0                	shl    eax,cl
   180609c44:	f7 d0                	not    eax
   180609c46:	21 82 58 0c 00 00    	and    DWORD PTR [rdx+0xc58],eax
   180609c4c:	8b 05 06 10 5c 03    	mov    eax,DWORD PTR [rip+0x35c1006]        # 0x183bcac58
   180609c52:	44 3b c8             	cmp    r9d,eax
   180609c55:	74 1b                	je     0x180609c72
   180609c57:	41 0f b7 c9          	movzx  ecx,r9w
   180609c5b:	8b c1                	mov    eax,ecx
   180609c5d:	83 e1 1f             	and    ecx,0x1f
   180609c60:	41 d3 e0             	shl    r8d,cl
   180609c63:	48 c1 e8 05          	shr    rax,0x5
   180609c67:	41 f7 d0             	not    r8d
   180609c6a:	45 21 84 86 a0 0c 00 	and    DWORD PTR [r14+rax*4+0xca0],r8d
   180609c71:	00 
   180609c72:	0f 31                	rdtsc
   180609c74:	48 c1 e2 20          	shl    rdx,0x20
   180609c78:	48 0b c2             	or     rax,rdx
   180609c7b:	48 2b 05 3e 0c 5c 03 	sub    rax,QWORD PTR [rip+0x35c0c3e]        # 0x183bca8c0
   180609c82:	48 89 05 37 0c 5c 03 	mov    QWORD PTR [rip+0x35c0c37],rax        # 0x183bca8c0
   180609c89:	41 c6 86 33 0d 00 00 	mov    BYTE PTR [r14+0xd33],0x0
   180609c90:	00 
   180609c91:	ff d3                	call   rbx
   180609c93:	4c 8d 5c 24 60       	lea    r11,[rsp+0x60]
   180609c98:	49 8b 5b 28          	mov    rbx,QWORD PTR [r11+0x28]
   180609c9c:	49 8b 6b 30          	mov    rbp,QWORD PTR [r11+0x30]
   180609ca0:	49 8b 73 38          	mov    rsi,QWORD PTR [r11+0x38]
   180609ca4:	49 8b e3             	mov    rsp,r11
   180609ca7:	41 5f                	pop    r15
   180609ca9:	41 5e                	pop    r14
   180609cab:	5f                   	pop    rdi
   180609cac:	c3                   	ret
