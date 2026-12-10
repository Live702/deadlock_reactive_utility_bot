
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180697770 <.text+0x696770>:
   180697770:	48 8b c4             	mov    rax,rsp
   180697773:	44 89 40 18          	mov    DWORD PTR [rax+0x18],r8d
   180697777:	55                   	push   rbp
   180697778:	53                   	push   rbx
   180697779:	56                   	push   rsi
   18069777a:	48 8d a8 18 fc ff ff 	lea    rbp,[rax-0x3e8]
   180697781:	48 81 ec d0 04 00 00 	sub    rsp,0x4d0
   180697788:	48 8b 35 39 ac ee 03 	mov    rsi,QWORD PTR [rip+0x3eeac39]        # 0x1845823c8
   18069778f:	48 8b 59 f0          	mov    rbx,QWORD PTR [rcx-0x10]
   180697793:	48 89 78 10          	mov    QWORD PTR [rax+0x10],rdi
   180697797:	48 8b f9             	mov    rdi,rcx
   18069779a:	4c 89 60 e0          	mov    QWORD PTR [rax-0x20],r12
   18069779e:	4c 89 68 d8          	mov    QWORD PTR [rax-0x28],r13
   1806977a2:	4c 89 70 d0          	mov    QWORD PTR [rax-0x30],r14
   1806977a6:	4c 8b f2             	mov    r14,rdx
   1806977a9:	48 85 f6             	test   rsi,rsi
   1806977ac:	74 1b                	je     0x1806977c9
   1806977ae:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1806977b1:	48 8d 15 f0 52 4a 02 	lea    rdx,[rip+0x24a52f0]        # 0x182b3caa8
   1806977b8:	48 8b ce             	mov    rcx,rsi
   1806977bb:	ff 10                	call   QWORD PTR [rax]
   1806977bd:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1806977c0:	48 8b d3             	mov    rdx,rbx
   1806977c3:	48 8b ce             	mov    rcx,rsi
   1806977c6:	ff 50 10             	call   QWORD PTR [rax+0x10]
   1806977c9:	48 8d 05 a0 1b 49 02 	lea    rax,[rip+0x2491ba0]        # 0x182b29370
   1806977d0:	48 c7 44 24 28 57 01 	mov    QWORD PTR [rsp+0x28],0x157
   1806977d7:	00 00 
   1806977d9:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1806977de:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1806977e3:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   1806977e8:	48 8d 05 01 1c 49 02 	lea    rax,[rip+0x2491c01]        # 0x182b293f0
   1806977ef:	45 33 ed             	xor    r13d,r13d
   1806977f2:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1806977f7:	48 8d 95 f0 03 00 00 	lea    rdx,[rbp+0x3f0]
   1806977fe:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   180697804:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   180697809:	f2 0f 11 4c 24 50    	movsd  QWORD PTR [rsp+0x50],xmm1
   18069780f:	4c 89 ad f0 03 00 00 	mov    QWORD PTR [rbp+0x3f0],r13
   180697816:	0f 29 44 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm0
   18069781b:	e8 a0 63 fe ff       	call   0x18067dbc0
   180697820:	48 8d 05 a1 1b 49 02 	lea    rax,[rip+0x2491ba1]        # 0x182b293c8
   180697827:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   18069782c:	48 8d 8d c0 01 00 00 	lea    rcx,[rbp+0x1c0]
   180697833:	b8 08 00 00 00       	mov    eax,0x8
   180697838:	66 89 85 b8 01 00 00 	mov    WORD PTR [rbp+0x1b8],ax
   18069783f:	e8 5c 68 fe ff       	call   0x18067e0a0
   180697844:	4c 8d 8d 00 04 00 00 	lea    r9,[rbp+0x400]
   18069784b:	4c 89 ad 88 03 00 00 	mov    QWORD PTR [rbp+0x388],r13
   180697852:	4d 8b c6             	mov    r8,r14
   180697855:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   18069785a:	48 8d 4f b8          	lea    rcx,[rdi-0x48]
   18069785e:	e8 0d ef ff ff       	call   0x180696770
   180697863:	8b 95 d0 00 00 00    	mov    edx,DWORD PTR [rbp+0xd0]
   180697869:	44 8b f2             	mov    r14d,edx
   18069786c:	41 c1 ee 1d          	shr    r14d,0x1d
   180697870:	8b c2                	mov    eax,edx
   180697872:	41 80 e6 01          	and    r14b,0x1
   180697876:	c1 e8 1b             	shr    eax,0x1b
   180697879:	a8 01                	test   al,0x1
   18069787b:	0f 85 d5 00 00 00    	jne    0x180697956
   180697881:	4c 89 bc 24 b0 04 00 	mov    QWORD PTR [rsp+0x4b0],r15
   180697888:	00 
   180697889:	4c 8b 7f f0          	mov    r15,QWORD PTR [rdi-0x10]
   18069788d:	45 84 f6             	test   r14b,r14b
   180697890:	0f 85 86 00 00 00    	jne    0x18069791c
   180697896:	c1 ea 0f             	shr    edx,0xf
   180697899:	49 8b cf             	mov    rcx,r15
   18069789c:	80 e2 01             	and    dl,0x1
   18069789f:	e8 2c 10 f5 ff       	call   0x1805e88d0
   1806978a4:	48 8b 8f e0 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4e0]
   1806978ab:	48 85 c9             	test   rcx,rcx
   1806978ae:	0f 84 9a 00 00 00    	je     0x18069794e
   1806978b4:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806978b7:	ff 50 30             	call   QWORD PTR [rax+0x30]
   1806978ba:	48 8b 8f f0 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4f0]
   1806978c1:	48 8d 95 f0 03 00 00 	lea    rdx,[rbp+0x3f0]
   1806978c8:	48 89 8d f0 03 00 00 	mov    QWORD PTR [rbp+0x3f0],rcx
   1806978cf:	44 8b c0             	mov    r8d,eax
   1806978d2:	48 8d 8d 08 04 00 00 	lea    rcx,[rbp+0x408]
   1806978d9:	e8 92 48 f7 ff       	call   0x18060c170
   1806978de:	e8 bd d8 f5 ff       	call   0x1805f51a0
   1806978e3:	4c 8b 8d 08 04 00 00 	mov    r9,QWORD PTR [rbp+0x408]
   1806978ea:	41 b8 01 00 00 00    	mov    r8d,0x1
   1806978f0:	48 8b 57 f0          	mov    rdx,QWORD PTR [rdi-0x10]
   1806978f4:	48 8b c8             	mov    rcx,rax
   1806978f7:	e8 64 d0 f7 ff       	call   0x180614960
   1806978fc:	48 8b 8f e0 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4e0]
   180697903:	48 85 c9             	test   rcx,rcx
   180697906:	74 0b                	je     0x180697913
   180697908:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18069790b:	ba 01 00 00 00       	mov    edx,0x1
   180697910:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180697913:	4c 89 af e0 04 00 00 	mov    QWORD PTR [rdi+0x4e0],r13
   18069791a:	eb 32                	jmp    0x18069794e
   18069791c:	48 8b 4f 50          	mov    rcx,QWORD PTR [rdi+0x50]
   180697920:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180697923:	ff 50 30             	call   QWORD PTR [rax+0x30]
   180697926:	48 8b 4f 50          	mov    rcx,QWORD PTR [rdi+0x50]
   18069792a:	8b d8                	mov    ebx,eax
   18069792c:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   18069792f:	4c 8b 42 28          	mov    r8,QWORD PTR [rdx+0x28]
   180697933:	48 8d 95 f0 03 00 00 	lea    rdx,[rbp+0x3f0]
   18069793a:	41 ff d0             	call   r8
   18069793d:	45 33 c9             	xor    r9d,r9d
   180697940:	44 8b c3             	mov    r8d,ebx
   180697943:	48 8b d0             	mov    rdx,rax
   180697946:	49 8b cf             	mov    rcx,r15
   180697949:	e8 82 68 f7 ff       	call   0x18060e1d0
   18069794e:	4c 8b bc 24 b0 04 00 	mov    r15,QWORD PTR [rsp+0x4b0]
   180697955:	00 
   180697956:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   18069795b:	e8 30 1b ff ff       	call   0x180689490
   180697960:	84 c0                	test   al,al
   180697962:	0f 84 4c 01 00 00    	je     0x180697ab4
   180697968:	44 38 af 30 09 00 00 	cmp    BYTE PTR [rdi+0x930],r13b
   18069796f:	74 54                	je     0x1806979c5
   180697971:	45 84 f6             	test   r14b,r14b
   180697974:	75 4f                	jne    0x1806979c5
   180697976:	8b 85 d0 00 00 00    	mov    eax,DWORD PTR [rbp+0xd0]
   18069797c:	c1 e8 1b             	shr    eax,0x1b
   18069797f:	a8 01                	test   al,0x1
   180697981:	74 26                	je     0x1806979a9
   180697983:	48 63 87 d8 04 00 00 	movsxd rax,DWORD PTR [rdi+0x4d8]
   18069798a:	85 c0                	test   eax,eax
   18069798c:	0f 88 22 01 00 00    	js     0x180697ab4
   180697992:	48 8b c8             	mov    rcx,rax
   180697995:	48 8b 87 c8 04 00 00 	mov    rax,QWORD PTR [rdi+0x4c8]
   18069799c:	48 8b 0c c8          	mov    rcx,QWORD PTR [rax+rcx*8]
   1806979a0:	48 8b 99 58 04 00 00 	mov    rbx,QWORD PTR [rcx+0x458]
   1806979a7:	eb 07                	jmp    0x1806979b0
   1806979a9:	48 8b 9f b8 04 00 00 	mov    rbx,QWORD PTR [rdi+0x4b8]
   1806979b0:	48 85 db             	test   rbx,rbx
   1806979b3:	0f 84 fb 00 00 00    	je     0x180697ab4
   1806979b9:	44 88 ab ec 02 00 00 	mov    BYTE PTR [rbx+0x2ec],r13b
   1806979c0:	e9 bf 00 00 00       	jmp    0x180697a84
   1806979c5:	48 8b 44 24 68       	mov    rax,QWORD PTR [rsp+0x68]
   1806979ca:	48 8d 95 f0 03 00 00 	lea    rdx,[rbp+0x3f0]
   1806979d1:	45 0f b6 c6          	movzx  r8d,r14b
   1806979d5:	48 89 85 f0 03 00 00 	mov    QWORD PTR [rbp+0x3f0],rax
   1806979dc:	48 8d 4f b8          	lea    rcx,[rdi-0x48]
   1806979e0:	e8 bb 90 fe ff       	call   0x180680aa0
   1806979e5:	48 8b d8             	mov    rbx,rax
   1806979e8:	45 84 f6             	test   r14b,r14b
   1806979eb:	74 74                	je     0x180697a61
   1806979ed:	48 8b 8f e0 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4e0]
   1806979f4:	48 85 c9             	test   rcx,rcx
   1806979f7:	74 5f                	je     0x180697a58
   1806979f9:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   1806979fc:	ff 52 30             	call   QWORD PTR [rdx+0x30]
   1806979ff:	48 8b 8f f0 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4f0]
   180697a06:	48 8d 95 f0 03 00 00 	lea    rdx,[rbp+0x3f0]
   180697a0d:	48 89 8d f0 03 00 00 	mov    QWORD PTR [rbp+0x3f0],rcx
   180697a14:	44 8b c0             	mov    r8d,eax
   180697a17:	48 8d 8d 08 04 00 00 	lea    rcx,[rbp+0x408]
   180697a1e:	e8 4d 47 f7 ff       	call   0x18060c170
   180697a23:	e8 78 d7 f5 ff       	call   0x1805f51a0
   180697a28:	4c 8b 8d 08 04 00 00 	mov    r9,QWORD PTR [rbp+0x408]
   180697a2f:	41 b8 01 00 00 00    	mov    r8d,0x1
   180697a35:	48 8b 57 f0          	mov    rdx,QWORD PTR [rdi-0x10]
   180697a39:	48 8b c8             	mov    rcx,rax
   180697a3c:	e8 1f cf f7 ff       	call   0x180614960
   180697a41:	48 8b 8f e0 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4e0]
   180697a48:	48 85 c9             	test   rcx,rcx
   180697a4b:	74 0b                	je     0x180697a58
   180697a4d:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180697a50:	ba 01 00 00 00       	mov    edx,0x1
   180697a55:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180697a58:	48 89 9f e0 04 00 00 	mov    QWORD PTR [rdi+0x4e0],rbx
   180697a5f:	eb 1e                	jmp    0x180697a7f
   180697a61:	48 8b 8f b8 04 00 00 	mov    rcx,QWORD PTR [rdi+0x4b8]
   180697a68:	48 85 c9             	test   rcx,rcx
   180697a6b:	74 0b                	je     0x180697a78
   180697a6d:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180697a70:	ba 01 00 00 00       	mov    edx,0x1
   180697a75:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180697a78:	48 89 9f b8 04 00 00 	mov    QWORD PTR [rdi+0x4b8],rbx
   180697a7f:	48 85 db             	test   rbx,rbx
   180697a82:	74 30                	je     0x180697ab4
   180697a84:	44 8b 85 00 04 00 00 	mov    r8d,DWORD PTR [rbp+0x400]
   180697a8b:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180697a90:	48 8d 4f b8          	lea    rcx,[rdi-0x48]
   180697a94:	4c 8b cb             	mov    r9,rbx
   180697a97:	41 f6 c0 01          	test   r8b,0x1
   180697a9b:	74 0e                	je     0x180697aab
   180697a9d:	41 83 e0 fe          	and    r8d,0xfffffffe
   180697aa1:	e8 0a dc fe ff       	call   0x1806856b0
   180697aa6:	41 8b dd             	mov    ebx,r13d
   180697aa9:	eb 0e                	jmp    0x180697ab9
   180697aab:	e8 10 f0 ff ff       	call   0x180696ac0
   180697ab0:	8b d8                	mov    ebx,eax
   180697ab2:	eb 05                	jmp    0x180697ab9
   180697ab4:	bb 02 00 00 00       	mov    ebx,0x2
   180697ab9:	8b 85 7c 03 00 00    	mov    eax,DWORD PTR [rbp+0x37c]
   180697abf:	4c 8b b4 24 b8 04 00 	mov    r14,QWORD PTR [rsp+0x4b8]
   180697ac6:	00 
   180697ac7:	4c 8b a4 24 c8 04 00 	mov    r12,QWORD PTR [rsp+0x4c8]
   180697ace:	00 
   180697acf:	48 8b bc 24 f8 04 00 	mov    rdi,QWORD PTR [rsp+0x4f8]
   180697ad6:	00 
   180697ad7:	48 8b 95 70 03 00 00 	mov    rdx,QWORD PTR [rbp+0x370]
   180697ade:	44 89 ad 68 03 00 00 	mov    DWORD PTR [rbp+0x368],r13d
   180697ae5:	a9 00 00 00 c0       	test   eax,0xc0000000
   180697aea:	75 56                	jne    0x180697b42
   180697aec:	48 85 d2             	test   rdx,rdx
   180697aef:	74 20                	je     0x180697b11
   180697af1:	48 8b 05 20 fa 32 02 	mov    rax,QWORD PTR [rip+0x232fa20]        # 0x1829c7518
   180697af8:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180697afb:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180697afe:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180697b01:	8b 85 7c 03 00 00    	mov    eax,DWORD PTR [rbp+0x37c]
   180697b07:	49 8b d5             	mov    rdx,r13
   180697b0a:	48 89 95 70 03 00 00 	mov    QWORD PTR [rbp+0x370],rdx
   180697b11:	44 89 ad 78 03 00 00 	mov    DWORD PTR [rbp+0x378],r13d
   180697b18:	a9 00 00 00 c0       	test   eax,0xc0000000
   180697b1d:	75 23                	jne    0x180697b42
   180697b1f:	48 85 d2             	test   rdx,rdx
   180697b22:	74 17                	je     0x180697b3b
   180697b24:	48 8b 05 ed f9 32 02 	mov    rax,QWORD PTR [rip+0x232f9ed]        # 0x1829c7518
   180697b2b:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180697b2e:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180697b31:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180697b34:	4c 89 ad 70 03 00 00 	mov    QWORD PTR [rbp+0x370],r13
   180697b3b:	44 89 ad 78 03 00 00 	mov    DWORD PTR [rbp+0x378],r13d
   180697b42:	48 8b 8d d8 01 00 00 	mov    rcx,QWORD PTR [rbp+0x1d8]
   180697b49:	4c 8b ac 24 c0 04 00 	mov    r13,QWORD PTR [rsp+0x4c0]
   180697b50:	00 
   180697b51:	48 85 c9             	test   rcx,rcx
   180697b54:	74 05                	je     0x180697b5b
   180697b56:	e8 b5 cf 07 00       	call   0x180714b10
   180697b5b:	48 8d 05 86 17 49 02 	lea    rax,[rip+0x2491786]        # 0x182b292e8
   180697b62:	48 8d 4c 24 60       	lea    rcx,[rsp+0x60]
   180697b67:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   180697b6c:	e8 8f 78 fe ff       	call   0x18067f400
   180697b71:	48 85 f6             	test   rsi,rsi
   180697b74:	74 09                	je     0x180697b7f
   180697b76:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180697b79:	48 8b ce             	mov    rcx,rsi
   180697b7c:	ff 50 08             	call   QWORD PTR [rax+0x8]
   180697b7f:	8b c3                	mov    eax,ebx
   180697b81:	48 81 c4 d0 04 00 00 	add    rsp,0x4d0
   180697b88:	5e                   	pop    rsi
   180697b89:	5b                   	pop    rbx
   180697b8a:	5d                   	pop    rbp
   180697b8b:	c3                   	ret
