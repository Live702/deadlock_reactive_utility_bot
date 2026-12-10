
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807d1920 <.text+0x7d0920>:
   1807d1920:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   1807d1925:	48 89 6c 24 18       	mov    QWORD PTR [rsp+0x18],rbp
   1807d192a:	56                   	push   rsi
   1807d192b:	57                   	push   rdi
   1807d192c:	41 56                	push   r14
   1807d192e:	48 83 ec 20          	sub    rsp,0x20
   1807d1932:	48 8d 05 17 0d 38 02 	lea    rax,[rip+0x2380d17]        # 0x182b52650
   1807d1939:	c6 41 08 00          	mov    BYTE PTR [rcx+0x8],0x0
   1807d193d:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807d1940:	48 8b f9             	mov    rdi,rcx
   1807d1943:	33 ed                	xor    ebp,ebp
   1807d1945:	4c 8b f2             	mov    r14,rdx
   1807d1948:	89 69 10             	mov    DWORD PTR [rcx+0x10],ebp
   1807d194b:	48 83 c1 20          	add    rcx,0x20
   1807d194f:	e8 9c 1d 97 01       	call   0x1821436f0
   1807d1954:	c6 87 88 48 00 00 01 	mov    BYTE PTR [rdi+0x4888],0x1
   1807d195b:	48 8d 05 c6 a8 31 02 	lea    rax,[rip+0x231a8c6]        # 0x182aec228
   1807d1962:	48 89 47 20          	mov    QWORD PTR [rdi+0x20],rax
   1807d1966:	48 8d 8f 28 49 00 00 	lea    rcx,[rdi+0x4928]
   1807d196d:	40 88 af 58 48 00 00 	mov    BYTE PTR [rdi+0x4858],bpl
   1807d1974:	48 8d 05 ed c4 2f 02 	lea    rax,[rip+0x22fc4ed]        # 0x182acde68
   1807d197b:	48 89 af 60 48 00 00 	mov    QWORD PTR [rdi+0x4860],rbp
   1807d1982:	48 89 af 68 48 00 00 	mov    QWORD PTR [rdi+0x4868],rbp
   1807d1989:	c7 87 70 48 00 00 00 	mov    DWORD PTR [rdi+0x4870],0xbf800000
   1807d1990:	00 80 bf 
   1807d1993:	c7 87 74 48 00 00 00 	mov    DWORD PTR [rdi+0x4874],0xbf800000
   1807d199a:	00 80 bf 
   1807d199d:	c7 87 78 48 00 00 00 	mov    DWORD PTR [rdi+0x4878],0x3f800000
   1807d19a4:	00 80 3f 
   1807d19a7:	c7 87 7c 48 00 00 00 	mov    DWORD PTR [rdi+0x487c],0x3f800000
   1807d19ae:	00 80 3f 
   1807d19b1:	40 88 af 80 48 00 00 	mov    BYTE PTR [rdi+0x4880],bpl
   1807d19b8:	48 89 af 90 48 00 00 	mov    QWORD PTR [rdi+0x4890],rbp
   1807d19bf:	48 89 af 98 48 00 00 	mov    QWORD PTR [rdi+0x4898],rbp
   1807d19c6:	40 88 af a8 48 00 00 	mov    BYTE PTR [rdi+0x48a8],bpl
   1807d19cd:	48 89 af b8 48 00 00 	mov    QWORD PTR [rdi+0x48b8],rbp
   1807d19d4:	48 89 af c0 48 00 00 	mov    QWORD PTR [rdi+0x48c0],rbp
   1807d19db:	89 af b0 48 00 00    	mov    DWORD PTR [rdi+0x48b0],ebp
   1807d19e1:	48 89 87 a0 48 00 00 	mov    QWORD PTR [rdi+0x48a0],rax
   1807d19e8:	48 89 af 00 49 00 00 	mov    QWORD PTR [rdi+0x4900],rbp
   1807d19ef:	48 89 af 08 49 00 00 	mov    QWORD PTR [rdi+0x4908],rbp
   1807d19f6:	48 89 af 10 49 00 00 	mov    QWORD PTR [rdi+0x4910],rbp
   1807d19fd:	f3 0f 10 05 6b 6f 1f 	movss  xmm0,DWORD PTR [rip+0x21f6f6b]        # 0x1829c8970
   1807d1a04:	02 
   1807d1a05:	f3 0f 11 87 18 49 00 	movss  DWORD PTR [rdi+0x4918],xmm0
   1807d1a0c:	00 
   1807d1a0d:	e8 0e de a7 ff       	call   0x18024f820
   1807d1a12:	c7 87 40 49 00 00 ff 	mov    DWORD PTR [rdi+0x4940],0xffffffff
   1807d1a19:	ff ff ff 
   1807d1a1c:	48 89 af 48 49 00 00 	mov    QWORD PTR [rdi+0x4948],rbp
   1807d1a23:	48 89 af 50 49 00 00 	mov    QWORD PTR [rdi+0x4950],rbp
   1807d1a2a:	48 c7 87 58 49 00 00 	mov    QWORD PTR [rdi+0x4958],0xffffffffffffffff
   1807d1a31:	ff ff ff ff 
   1807d1a35:	48 63 8f 48 49 00 00 	movsxd rcx,DWORD PTR [rdi+0x4948]
   1807d1a3c:	3b e9                	cmp    ebp,ecx
   1807d1a3e:	7e 29                	jle    0x1807d1a69
   1807d1a40:	48 8d 1c 8d 00 00 00 	lea    rbx,[rcx*4+0x0]
   1807d1a47:	00 
   1807d1a48:	48 03 dd             	add    rbx,rbp
   1807d1a4b:	48 3b dd             	cmp    rbx,rbp
   1807d1a4e:	73 13                	jae    0x1807d1a63
   1807d1a50:	f6 c3 03             	test   bl,0x3
   1807d1a53:	74 05                	je     0x1807d1a5a
   1807d1a55:	e8 b6 c0 0d 02       	call   0x1828adb10
   1807d1a5a:	48 83 c3 04          	add    rbx,0x4
   1807d1a5e:	48 3b dd             	cmp    rbx,rbp
   1807d1a61:	72 ed                	jb     0x1807d1a50
   1807d1a63:	89 af 48 49 00 00    	mov    DWORD PTR [rdi+0x4948],ebp
   1807d1a69:	48 89 af 68 49 00 00 	mov    QWORD PTR [rdi+0x4968],rbp
   1807d1a70:	48 8d 8f d4 4a 00 00 	lea    rcx,[rdi+0x4ad4]
   1807d1a77:	48 89 af 70 49 00 00 	mov    QWORD PTR [rdi+0x4970],rbp
   1807d1a7e:	33 c0                	xor    eax,eax
   1807d1a80:	89 af 60 49 00 00    	mov    DWORD PTR [rdi+0x4960],ebp
   1807d1a86:	0f 57 db             	xorps  xmm3,xmm3
   1807d1a89:	f3 0f 10 05 df 6e 1f 	movss  xmm0,DWORD PTR [rip+0x21f6edf]        # 0x1829c8970
   1807d1a90:	02 
   1807d1a91:	0f 57 d2             	xorps  xmm2,xmm2
   1807d1a94:	f3 0f 11 87 88 49 00 	movss  DWORD PTR [rdi+0x4988],xmm0
   1807d1a9b:	00 
   1807d1a9c:	0f 57 c0             	xorps  xmm0,xmm0
   1807d1a9f:	f3 0f 10 0d c9 6e 1f 	movss  xmm1,DWORD PTR [rip+0x21f6ec9]        # 0x1829c8970
   1807d1aa6:	02 
   1807d1aa7:	f3 0f 11 8f 8c 49 00 	movss  DWORD PTR [rdi+0x498c],xmm1
   1807d1aae:	00 
   1807d1aaf:	0f 57 c9             	xorps  xmm1,xmm1
   1807d1ab2:	48 c7 87 9c 49 00 00 	mov    QWORD PTR [rdi+0x499c],0xffffffffffffffff
   1807d1ab9:	ff ff ff ff 
   1807d1abd:	48 89 af a8 49 00 00 	mov    QWORD PTR [rdi+0x49a8],rbp
   1807d1ac4:	48 89 af b0 49 00 00 	mov    QWORD PTR [rdi+0x49b0],rbp
   1807d1acb:	48 89 af 90 49 00 00 	mov    QWORD PTR [rdi+0x4990],rbp
   1807d1ad2:	89 af 98 49 00 00    	mov    DWORD PTR [rdi+0x4998],ebp
   1807d1ad8:	0f 11 87 b8 49 00 00 	movups XMMWORD PTR [rdi+0x49b8],xmm0
   1807d1adf:	48 89 87 c8 49 00 00 	mov    QWORD PTR [rdi+0x49c8],rax
   1807d1ae6:	48 89 af d0 49 00 00 	mov    QWORD PTR [rdi+0x49d0],rbp
   1807d1aed:	0f 57 c0             	xorps  xmm0,xmm0
   1807d1af0:	48 89 af d8 49 00 00 	mov    QWORD PTR [rdi+0x49d8],rbp
   1807d1af7:	89 af e4 49 00 00    	mov    DWORD PTR [rdi+0x49e4],ebp
   1807d1afd:	48 c7 87 e8 49 00 00 	mov    QWORD PTR [rdi+0x49e8],0xffffffffffffffff
   1807d1b04:	ff ff ff ff 
   1807d1b08:	c7 87 e0 49 00 00 ff 	mov    DWORD PTR [rdi+0x49e0],0xffffffff
   1807d1b0f:	ff ff ff 
   1807d1b12:	48 89 af f8 49 00 00 	mov    QWORD PTR [rdi+0x49f8],rbp
   1807d1b19:	48 89 af 00 4a 00 00 	mov    QWORD PTR [rdi+0x4a00],rbp
   1807d1b20:	0f 11 87 08 4a 00 00 	movups XMMWORD PTR [rdi+0x4a08],xmm0
   1807d1b27:	48 89 87 18 4a 00 00 	mov    QWORD PTR [rdi+0x4a18],rax
   1807d1b2e:	48 89 af 20 4a 00 00 	mov    QWORD PTR [rdi+0x4a20],rbp
   1807d1b35:	0f 57 c0             	xorps  xmm0,xmm0
   1807d1b38:	48 89 af 28 4a 00 00 	mov    QWORD PTR [rdi+0x4a28],rbp
   1807d1b3f:	89 af 34 4a 00 00    	mov    DWORD PTR [rdi+0x4a34],ebp
   1807d1b45:	48 c7 87 38 4a 00 00 	mov    QWORD PTR [rdi+0x4a38],0xffffffffffffffff
   1807d1b4c:	ff ff ff ff 
   1807d1b50:	c7 87 30 4a 00 00 ff 	mov    DWORD PTR [rdi+0x4a30],0xffffffff
   1807d1b57:	ff ff ff 
   1807d1b5a:	48 89 af 48 4a 00 00 	mov    QWORD PTR [rdi+0x4a48],rbp
   1807d1b61:	48 89 af 50 4a 00 00 	mov    QWORD PTR [rdi+0x4a50],rbp
   1807d1b68:	0f 11 87 58 4a 00 00 	movups XMMWORD PTR [rdi+0x4a58],xmm0
   1807d1b6f:	48 89 87 68 4a 00 00 	mov    QWORD PTR [rdi+0x4a68],rax
   1807d1b76:	48 89 af 70 4a 00 00 	mov    QWORD PTR [rdi+0x4a70],rbp
   1807d1b7d:	48 89 af 78 4a 00 00 	mov    QWORD PTR [rdi+0x4a78],rbp
   1807d1b84:	89 af 84 4a 00 00    	mov    DWORD PTR [rdi+0x4a84],ebp
   1807d1b8a:	48 c7 87 88 4a 00 00 	mov    QWORD PTR [rdi+0x4a88],0xffffffffffffffff
   1807d1b91:	ff ff ff ff 
   1807d1b95:	c7 87 80 4a 00 00 ff 	mov    DWORD PTR [rdi+0x4a80],0xffffffff
   1807d1b9c:	ff ff ff 
   1807d1b9f:	89 af 98 4a 00 00    	mov    DWORD PTR [rdi+0x4a98],ebp
   1807d1ba5:	f3 0f 10 05 c3 6d 1f 	movss  xmm0,DWORD PTR [rip+0x21f6dc3]        # 0x1829c8970
   1807d1bac:	02 
   1807d1bad:	f3 0f 11 87 9c 4a 00 	movss  DWORD PTR [rdi+0x4a9c],xmm0
   1807d1bb4:	00 
   1807d1bb5:	66 89 87 a0 4a 00 00 	mov    WORD PTR [rdi+0x4aa0],ax
   1807d1bbc:	48 89 af b0 4a 00 00 	mov    QWORD PTR [rdi+0x4ab0],rbp
   1807d1bc3:	48 89 af b8 4a 00 00 	mov    QWORD PTR [rdi+0x4ab8],rbp
   1807d1bca:	89 af a8 4a 00 00    	mov    DWORD PTR [rdi+0x4aa8],ebp
   1807d1bd0:	c7 87 c0 4a 00 00 ff 	mov    DWORD PTR [rdi+0x4ac0],0xffffffff
   1807d1bd7:	ff ff ff 
   1807d1bda:	88 87 c4 4a 00 00    	mov    BYTE PTR [rdi+0x4ac4],al
   1807d1be0:	f2 0f 10 05 28 71 1f 	movsd  xmm0,QWORD PTR [rip+0x21f7128]        # 0x1829c8d10
   1807d1be7:	02 
   1807d1be8:	f2 0f 11 87 c8 4a 00 	movsd  QWORD PTR [rdi+0x4ac8],xmm0
   1807d1bef:	00 
   1807d1bf0:	8b 05 22 71 1f 02    	mov    eax,DWORD PTR [rip+0x21f7122]        # 0x1829c8d18
   1807d1bf6:	89 87 d0 4a 00 00    	mov    DWORD PTR [rdi+0x4ad0],eax
   1807d1bfc:	e8 7f de a7 ff       	call   0x18024fa80
   1807d1c01:	89 af e0 4a 00 00    	mov    DWORD PTR [rdi+0x4ae0],ebp
   1807d1c07:	33 c0                	xor    eax,eax
   1807d1c09:	f3 0f 10 05 5f 6d 1f 	movss  xmm0,DWORD PTR [rip+0x21f6d5f]        # 0x1829c8970
   1807d1c10:	02 
   1807d1c11:	f3 0f 11 87 e4 4a 00 	movss  DWORD PTR [rdi+0x4ae4],xmm0
   1807d1c18:	00 
   1807d1c19:	f3 0f 10 0d 4f 6d 1f 	movss  xmm1,DWORD PTR [rip+0x21f6d4f]        # 0x1829c8970
   1807d1c20:	02 
   1807d1c21:	f3 0f 11 8f e8 4a 00 	movss  DWORD PTR [rdi+0x4ae8],xmm1
   1807d1c28:	00 
   1807d1c29:	f3 0f 10 05 3f 6d 1f 	movss  xmm0,DWORD PTR [rip+0x21f6d3f]        # 0x1829c8970
   1807d1c30:	02 
   1807d1c31:	f3 0f 11 87 ec 4a 00 	movss  DWORD PTR [rdi+0x4aec],xmm0
   1807d1c38:	00 
   1807d1c39:	0f 57 c0             	xorps  xmm0,xmm0
   1807d1c3c:	89 af f0 4a 00 00    	mov    DWORD PTR [rdi+0x4af0],ebp
   1807d1c42:	f3 0f 10 0d 26 6d 1f 	movss  xmm1,DWORD PTR [rip+0x21f6d26]        # 0x1829c8970
   1807d1c49:	02 
   1807d1c4a:	f3 0f 11 8f f4 4a 00 	movss  DWORD PTR [rdi+0x4af4],xmm1
   1807d1c51:	00 
   1807d1c52:	c7 87 f8 4a 00 00 ff 	mov    DWORD PTR [rdi+0x4af8],0xffffffff
   1807d1c59:	ff ff ff 
   1807d1c5c:	48 89 af 00 4b 00 00 	mov    QWORD PTR [rdi+0x4b00],rbp
   1807d1c63:	48 89 af 08 4b 00 00 	mov    QWORD PTR [rdi+0x4b08],rbp
   1807d1c6a:	0f 11 87 10 4b 00 00 	movups XMMWORD PTR [rdi+0x4b10],xmm0
   1807d1c71:	48 89 87 20 4b 00 00 	mov    QWORD PTR [rdi+0x4b20],rax
   1807d1c78:	48 89 af 28 4b 00 00 	mov    QWORD PTR [rdi+0x4b28],rbp
   1807d1c7f:	48 89 af 30 4b 00 00 	mov    QWORD PTR [rdi+0x4b30],rbp
   1807d1c86:	89 af 3c 4b 00 00    	mov    DWORD PTR [rdi+0x4b3c],ebp
   1807d1c8c:	48 c7 87 40 4b 00 00 	mov    QWORD PTR [rdi+0x4b40],0xffffffffffffffff
   1807d1c93:	ff ff ff ff 
   1807d1c97:	c7 87 38 4b 00 00 ff 	mov    DWORD PTR [rdi+0x4b38],0xffffffff
   1807d1c9e:	ff ff ff 
   1807d1ca1:	48 89 af 58 4b 00 00 	mov    QWORD PTR [rdi+0x4b58],rbp
   1807d1ca8:	48 8d 8f a4 4b 00 00 	lea    rcx,[rdi+0x4ba4]
   1807d1caf:	48 89 af 60 4b 00 00 	mov    QWORD PTR [rdi+0x4b60],rbp
   1807d1cb6:	89 af 50 4b 00 00    	mov    DWORD PTR [rdi+0x4b50],ebp
   1807d1cbc:	f3 0f 10 05 ac 6c 1f 	movss  xmm0,DWORD PTR [rip+0x21f6cac]        # 0x1829c8970
   1807d1cc3:	02 
   1807d1cc4:	f3 0f 11 87 68 4b 00 	movss  DWORD PTR [rdi+0x4b68],xmm0
   1807d1ccb:	00 
   1807d1ccc:	48 89 af 78 4b 00 00 	mov    QWORD PTR [rdi+0x4b78],rbp
   1807d1cd3:	48 89 af 80 4b 00 00 	mov    QWORD PTR [rdi+0x4b80],rbp
   1807d1cda:	89 af 70 4b 00 00    	mov    DWORD PTR [rdi+0x4b70],ebp
   1807d1ce0:	f3 0f 10 05 88 6c 1f 	movss  xmm0,DWORD PTR [rip+0x21f6c88]        # 0x1829c8970
   1807d1ce7:	02 
   1807d1ce8:	f3 0f 11 87 88 4b 00 	movss  DWORD PTR [rdi+0x4b88],xmm0
   1807d1cef:	00 
   1807d1cf0:	e8 2b db a7 ff       	call   0x18024f820
   1807d1cf5:	48 8d 8f a8 4b 00 00 	lea    rcx,[rdi+0x4ba8]
   1807d1cfc:	e8 1f db a7 ff       	call   0x18024f820
   1807d1d01:	48 89 af b8 4b 00 00 	mov    QWORD PTR [rdi+0x4bb8],rbp
   1807d1d08:	48 8d 8f dc 4b 00 00 	lea    rcx,[rdi+0x4bdc]
   1807d1d0f:	48 89 af c0 4b 00 00 	mov    QWORD PTR [rdi+0x4bc0],rbp
   1807d1d16:	89 af b0 4b 00 00    	mov    DWORD PTR [rdi+0x4bb0],ebp
   1807d1d1c:	c6 87 cc 4b 00 00 01 	mov    BYTE PTR [rdi+0x4bcc],0x1
   1807d1d23:	f2 0f 10 05 d5 6f 1f 	movsd  xmm0,QWORD PTR [rip+0x21f6fd5]        # 0x1829c8d00
   1807d1d2a:	02 
   1807d1d2b:	f2 0f 11 87 d0 4b 00 	movsd  QWORD PTR [rdi+0x4bd0],xmm0
   1807d1d32:	00 
   1807d1d33:	8b 05 cf 6f 1f 02    	mov    eax,DWORD PTR [rip+0x21f6fcf]        # 0x1829c8d08
   1807d1d39:	89 87 d8 4b 00 00    	mov    DWORD PTR [rdi+0x4bd8],eax
   1807d1d3f:	e8 dc da a7 ff       	call   0x18024f820
   1807d1d44:	f3 0f 10 05 24 6c 1f 	movss  xmm0,DWORD PTR [rip+0x21f6c24]        # 0x1829c8970
   1807d1d4b:	02 
   1807d1d4c:	49 8b ce             	mov    rcx,r14
   1807d1d4f:	f3 0f 11 87 e4 4b 00 	movss  DWORD PTR [rdi+0x4be4],xmm0
   1807d1d56:	00 
   1807d1d57:	e8 04 88 3a 00       	call   0x180b7a560
   1807d1d5c:	48 85 c0             	test   rax,rax
   1807d1d5f:	74 07                	je     0x1807d1d68
   1807d1d61:	0f b6 a8 29 0d 00 00 	movzx  ebp,BYTE PTR [rax+0xd29]
   1807d1d68:	e8 93 d2 0b 00       	call   0x18088f000
   1807d1d6d:	48 8b c8             	mov    rcx,rax
   1807d1d70:	e8 cb fb 0b 00       	call   0x180891940
   1807d1d75:	48 8b f0             	mov    rsi,rax
   1807d1d78:	48 85 c0             	test   rax,rax
   1807d1d7b:	75 0c                	jne    0x1807d1d89
   1807d1d7d:	48 8b 05 a4 07 49 03 	mov    rax,QWORD PTR [rip+0x34907a4]        # 0x183c62528
   1807d1d84:	8b 58 58             	mov    ebx,DWORD PTR [rax+0x58]
   1807d1d87:	eb 1e                	jmp    0x1807d1da7
   1807d1d89:	40 0f b6 d5          	movzx  edx,bpl
   1807d1d8d:	48 8b ce             	mov    rcx,rsi
   1807d1d90:	e8 5b 52 3e 00       	call   0x180bb6ff0
   1807d1d95:	48 85 c0             	test   rax,rax
   1807d1d98:	74 07                	je     0x1807d1da1
   1807d1d9a:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
   1807d1d9d:	85 db                	test   ebx,ebx
   1807d1d9f:	75 06                	jne    0x1807d1da7
   1807d1da1:	8b 9e ac 00 00 00    	mov    ebx,DWORD PTR [rsi+0xac]
   1807d1da7:	e8 54 0f 29 01       	call   0x181a62d00
   1807d1dac:	48 8b c8             	mov    rcx,rax
   1807d1daf:	8b d3                	mov    edx,ebx
   1807d1db1:	e8 da 79 a8 01       	call   0x182259790
   1807d1db6:	48 83 78 18 0f       	cmp    QWORD PTR [rax+0x18],0xf
   1807d1dbb:	76 03                	jbe    0x1807d1dc0
   1807d1dbd:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1807d1dc0:	40 0f b6 d5          	movzx  edx,bpl
   1807d1dc4:	48 8d 0d 7d 1d 38 02 	lea    rcx,[rip+0x2381d7d]        # 0x182b53b48
   1807d1dcb:	4c 8b c0             	mov    r8,rax
   1807d1dce:	ff 15 8c 15 1d 02    	call   QWORD PTR [rip+0x21d158c]        # 0x1829a3360
   1807d1dd4:	e8 57 90 f7 ff       	call   0x18074ae30
   1807d1dd9:	8b d3                	mov    edx,ebx
   1807d1ddb:	48 8b c8             	mov    rcx,rax
   1807d1dde:	e8 0d 94 f7 ff       	call   0x18074b1f0
   1807d1de3:	48 89 87 98 4b 00 00 	mov    QWORD PTR [rdi+0x4b98],rax
   1807d1dea:	48 85 c0             	test   rax,rax
   1807d1ded:	75 19                	jne    0x1807d1e08
   1807d1def:	e8 3c 90 f7 ff       	call   0x18074ae30
   1807d1df4:	ba 01 00 00 00       	mov    edx,0x1
   1807d1df9:	48 8b c8             	mov    rcx,rax
   1807d1dfc:	e8 ef 93 f7 ff       	call   0x18074b1f0
   1807d1e01:	48 89 87 98 4b 00 00 	mov    QWORD PTR [rdi+0x4b98],rax
   1807d1e08:	4c 89 77 18          	mov    QWORD PTR [rdi+0x18],r14
   1807d1e0c:	ba 10 00 00 00       	mov    edx,0x10
   1807d1e11:	49 8b ce             	mov    rcx,r14
   1807d1e14:	49 89 be 00 1f 00 00 	mov    QWORD PTR [r14+0x1f00],rdi
   1807d1e1b:	e8 d0 92 63 00       	call   0x180e0b0f0
   1807d1e20:	49 8b 8e 00 1f 00 00 	mov    rcx,QWORD PTR [r14+0x1f00]
   1807d1e27:	33 d2                	xor    edx,edx
   1807d1e29:	e8 82 ad 05 00       	call   0x18082cbb0
   1807d1e2e:	49 8d 8e 10 06 00 00 	lea    rcx,[r14+0x610]
   1807d1e35:	ba 20 00 00 00       	mov    edx,0x20
   1807d1e3a:	e8 51 c5 5c 01       	call   0x181d9e390
   1807d1e3f:	f2 0f 10 05 a9 6e 1f 	movsd  xmm0,QWORD PTR [rip+0x21f6ea9]        # 0x1829c8cf0
   1807d1e46:	02 
   1807d1e47:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   1807d1e4c:	f2 0f 11 87 2c 49 00 	movsd  QWORD PTR [rdi+0x492c],xmm0
   1807d1e53:	00 
   1807d1e54:	49 8b ce             	mov    rcx,r14
   1807d1e57:	8b 05 9b 6e 1f 02    	mov    eax,DWORD PTR [rip+0x21f6e9b]        # 0x1829c8cf8
   1807d1e5d:	89 87 34 49 00 00    	mov    DWORD PTR [rdi+0x4934],eax
   1807d1e63:	e8 88 87 3a 00       	call   0x180b7a5f0
   1807d1e68:	48 8b 8f 98 4b 00 00 	mov    rcx,QWORD PTR [rdi+0x4b98]
   1807d1e6f:	8b 00                	mov    eax,DWORD PTR [rax]
   1807d1e71:	99                   	cdq
   1807d1e72:	f7 b9 0c 01 00 00    	idiv   DWORD PTR [rcx+0x10c]
   1807d1e78:	48 8b cf             	mov    rcx,rdi
   1807d1e7b:	89 97 e0 4b 00 00    	mov    DWORD PTR [rdi+0x4be0],edx
   1807d1e81:	e8 ca a7 01 00       	call   0x1807ec650
   1807d1e86:	48 89 87 90 4b 00 00 	mov    QWORD PTR [rdi+0x4b90],rax
   1807d1e8d:	4c 8d 05 f4 b1 36 02 	lea    r8,[rip+0x236b1f4]        # 0x182b3d088
   1807d1e94:	c6 47 08 01          	mov    BYTE PTR [rdi+0x8],0x1
   1807d1e98:	41 b1 01             	mov    r9b,0x1
   1807d1e9b:	48 8b 0d 6e c1 b1 03 	mov    rcx,QWORD PTR [rip+0x3b1c16e]        # 0x1842ee010
   1807d1ea2:	48 8b d7             	mov    rdx,rdi
   1807d1ea5:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807d1ea8:	ff 50 18             	call   QWORD PTR [rax+0x18]
   1807d1eab:	48 8b 5c 24 48       	mov    rbx,QWORD PTR [rsp+0x48]
   1807d1eb0:	48 8b 6c 24 50       	mov    rbp,QWORD PTR [rsp+0x50]
   1807d1eb5:	89 47 10             	mov    DWORD PTR [rdi+0x10],eax
   1807d1eb8:	48 8b c7             	mov    rax,rdi
   1807d1ebb:	48 83 c4 20          	add    rsp,0x20
   1807d1ebf:	41 5e                	pop    r14
   1807d1ec1:	5f                   	pop    rdi
   1807d1ec2:	5e                   	pop    rsi
   1807d1ec3:	c3                   	ret
