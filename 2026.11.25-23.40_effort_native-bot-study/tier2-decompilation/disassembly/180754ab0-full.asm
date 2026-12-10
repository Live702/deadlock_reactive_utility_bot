
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180754ab0 <.text+0x753ab0>:
   180754ab0:	40 55                	rex push rbp
   180754ab2:	56                   	push   rsi
   180754ab3:	57                   	push   rdi
   180754ab4:	48 8b ec             	mov    rbp,rsp
   180754ab7:	48 81 ec 80 00 00 00 	sub    rsp,0x80
   180754abe:	48 83 ba 40 01 00 00 	cmp    QWORD PTR [rdx+0x140],0x0
   180754ac5:	00 
   180754ac6:	48 8b fa             	mov    rdi,rdx
   180754ac9:	48 8b f1             	mov    rsi,rcx
   180754acc:	74 12                	je     0x180754ae0
   180754ace:	33 d2                	xor    edx,edx
   180754ad0:	48 8b cf             	mov    rcx,rdi
   180754ad3:	e8 f8 8f 15 02       	call   0x1828adad0
   180754ad8:	84 c0                	test   al,al
   180754ada:	0f 84 78 01 00 00    	je     0x180754c58
   180754ae0:	48 8b 8f 20 01 00 00 	mov    rcx,QWORD PTR [rdi+0x120]
   180754ae7:	4c 8d 45 28          	lea    r8,[rbp+0x28]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180754aeb <.text+0x753aeb>:
   180754aeb:	48 89 9c 24 a0 00 00 	mov    QWORD PTR [rsp+0xa0],rbx
   180754af2:	00 
   180754af3:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
   180754af7:	48 8d 1d 4a 7a 3d 02 	lea    rbx,[rip+0x23d7a4a]        # 0x182b2c548
   180754afe:	4c 89 74 24 78       	mov    QWORD PTR [rsp+0x78],r14
   180754b03:	45 33 c9             	xor    r9d,r9d
   180754b06:	48 89 5d d8          	mov    QWORD PTR [rbp-0x28],rbx
   180754b0a:	4c 89 7c 24 70       	mov    QWORD PTR [rsp+0x70],r15
   180754b0f:	c7 45 28 ff ff ff ff 	mov    DWORD PTR [rbp+0x28],0xffffffff
   180754b16:	c7 45 d0 60 26 43 0b 	mov    DWORD PTR [rbp-0x30],0xb432660
   180754b1d:	c7 45 d4 ff ff ff ff 	mov    DWORD PTR [rbp-0x2c],0xffffffff
   180754b24:	e8 77 b0 14 02       	call   0x18289fba0
   180754b29:	4c 8b f0             	mov    r14,rax
   180754b2c:	48 85 c0             	test   rax,rax
   180754b2f:	74 14                	je     0x180754b45
   180754b31:	4c 8b c3             	mov    r8,rbx
   180754b34:	48 8d 15 35 42 27 02 	lea    rdx,[rip+0x2274235]        # 0x1829c8d70
   180754b3b:	48 8b cf             	mov    rcx,rdi
   180754b3e:	e8 2d d0 b5 ff       	call   0x1802b1b70
   180754b43:	eb 25                	jmp    0x180754b6a
   180754b45:	48 8b 8f 20 01 00 00 	mov    rcx,QWORD PTR [rdi+0x120]
   180754b4c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754b50:	c7 45 e0 60 26 43 0b 	mov    DWORD PTR [rbp-0x20],0xb432660
   180754b57:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754b5e:	48 89 5d e8          	mov    QWORD PTR [rbp-0x18],rbx
   180754b62:	e8 49 5d 15 02       	call   0x1828aa8b0
   180754b67:	4c 8b f0             	mov    r14,rax
   180754b6a:	48 63 1e             	movsxd rbx,DWORD PTR [rsi]
   180754b6d:	48 8d 4d 30          	lea    rcx,[rbp+0x30]
   180754b71:	45 33 ff             	xor    r15d,r15d
   180754b74:	c7 45 c4 08 00 00 c0 	mov    DWORD PTR [rbp-0x3c],0xc0000008
   180754b7b:	44 89 7d c0          	mov    DWORD PTR [rbp-0x40],r15d
   180754b7f:	4c 89 7d c8          	mov    QWORD PTR [rbp-0x38],r15
   180754b83:	e8 78 1c 30 01       	call   0x181a56800
   180754b88:	48 8b 4d 30          	mov    rcx,QWORD PTR [rbp+0x30]
   180754b8c:	48 8d 55 38          	lea    rdx,[rbp+0x38]
   180754b90:	4c 8b c3             	mov    r8,rbx
   180754b93:	e8 38 2e 11 02       	call   0x1828679d0
   180754b98:	48 8b 4d 38          	mov    rcx,QWORD PTR [rbp+0x38]
   180754b9c:	48 85 c9             	test   rcx,rcx
   180754b9f:	74 73                	je     0x180754c14
   180754ba1:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
   180754ba4:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   180754ba7:	a9 ff ff ff 3f       	test   eax,0x3fffffff
   180754bac:	76 10                	jbe    0x180754bbe
   180754bae:	0f ba e0 1e          	bt     eax,0x1e
   180754bb2:	48 8d 45 c8          	lea    rax,[rbp-0x38]
   180754bb6:	48 0f 43 45 c8       	cmovae rax,QWORD PTR [rbp-0x38]
   180754bbb:	44 88 38             	mov    BYTE PTR [rax],r15b
   180754bbe:	81 65 c0 00 00 00 c0 	and    DWORD PTR [rbp-0x40],0xc0000000
   180754bc5:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
   180754bc9:	33 d2                	xor    edx,edx
   180754bcb:	44 88 7c 24 20       	mov    BYTE PTR [rsp+0x20],r15b
   180754bd0:	41 b9 ff ff ff ff    	mov    r9d,0xffffffff
   180754bd6:	ff 15 bc e7 24 02    	call   QWORD PTR [rip+0x224e7bc]        # 0x1829a3398
   180754bdc:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
   180754bdf:	0f ba e0 1e          	bt     eax,0x1e
   180754be3:	73 11                	jae    0x180754bf6
   180754be5:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
   180754be9:	41 b0 1a             	mov    r8b,0x1a
   180754bec:	49 8b ce             	mov    rcx,r14
   180754bef:	e8 4c 71 15 02       	call   0x1828abd40
   180754bf4:	eb 44                	jmp    0x180754c3a
   180754bf6:	a9 ff ff ff 3f       	test   eax,0x3fffffff
   180754bfb:	48 8d 15 a4 c3 26 02 	lea    rdx,[rip+0x226c3a4]        # 0x1829c0fa6
   180754c02:	41 b0 1a             	mov    r8b,0x1a
   180754c05:	49 8b ce             	mov    rcx,r14
   180754c08:	48 0f 47 55 c8       	cmova  rdx,QWORD PTR [rbp-0x38]
   180754c0d:	e8 2e 71 15 02       	call   0x1828abd40
   180754c12:	eb 26                	jmp    0x180754c3a
   180754c14:	48 63 1e             	movsxd rbx,DWORD PTR [rsi]
   180754c17:	45 33 c9             	xor    r9d,r9d
   180754c1a:	44 88 7c 24 30       	mov    BYTE PTR [rsp+0x30],r15b
   180754c1f:	41 b0 14             	mov    r8b,0x14
   180754c22:	44 89 7c 24 28       	mov    DWORD PTR [rsp+0x28],r15d
   180754c27:	b2 03                	mov    dl,0x3
   180754c29:	49 8b ce             	mov    rcx,r14
   180754c2c:	4c 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],r15
   180754c31:	e8 ea 0e 15 02       	call   0x1828a5b20
   180754c36:	49 89 5e 08          	mov    QWORD PTR [r14+0x8],rbx
   180754c3a:	33 d2                	xor    edx,edx
   180754c3c:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
   180754c40:	ff 15 42 e7 24 02    	call   QWORD PTR [rip+0x224e742]        # 0x1829a3388
   180754c46:	4c 8b 7c 24 70       	mov    r15,QWORD PTR [rsp+0x70]
   180754c4b:	4c 8b 74 24 78       	mov    r14,QWORD PTR [rsp+0x78]
   180754c50:	48 8b 9c 24 a0 00 00 	mov    rbx,QWORD PTR [rsp+0xa0]
   180754c57:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180754c58 <.text+0x753c58>:
   180754c58:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754c5f:	00 
   180754c60:	74 0e                	je     0x180754c70
   180754c62:	33 d2                	xor    edx,edx
   180754c64:	48 8b cf             	mov    rcx,rdi
   180754c67:	e8 64 8e 15 02       	call   0x1828adad0
   180754c6c:	84 c0                	test   al,al
   180754c6e:	74 29                	je     0x180754c99
   180754c70:	48 8d 05 e1 78 3d 02 	lea    rax,[rip+0x23d78e1]        # 0x182b2c558
   180754c77:	c7 45 e0 76 f9 df 50 	mov    DWORD PTR [rbp-0x20],0x50dff976
   180754c7e:	4c 8d 46 04          	lea    r8,[rsi+0x4]
   180754c82:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754c86:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754c8a:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754c91:	48 8b cf             	mov    rcx,rdi
   180754c94:	e8 d7 3d af ff       	call   0x180248a70
   180754c99:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754ca0:	00 
   180754ca1:	74 0e                	je     0x180754cb1
   180754ca3:	33 d2                	xor    edx,edx
   180754ca5:	48 8b cf             	mov    rcx,rdi
   180754ca8:	e8 23 8e 15 02       	call   0x1828adad0
   180754cad:	84 c0                	test   al,al
   180754caf:	74 29                	je     0x180754cda
   180754cb1:	48 8d 05 b8 78 3d 02 	lea    rax,[rip+0x23d78b8]        # 0x182b2c570
   180754cb8:	c7 45 e0 f4 a9 36 01 	mov    DWORD PTR [rbp-0x20],0x136a9f4
   180754cbf:	4c 8d 46 08          	lea    r8,[rsi+0x8]
   180754cc3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754cc7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754ccb:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754cd2:	48 8b cf             	mov    rcx,rdi
   180754cd5:	e8 96 3d af ff       	call   0x180248a70
   180754cda:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754ce1:	00 
   180754ce2:	74 0e                	je     0x180754cf2
   180754ce4:	33 d2                	xor    edx,edx
   180754ce6:	48 8b cf             	mov    rcx,rdi
   180754ce9:	e8 e2 8d 15 02       	call   0x1828adad0
   180754cee:	84 c0                	test   al,al
   180754cf0:	74 23                	je     0x180754d15
   180754cf2:	48 8d 05 97 78 3d 02 	lea    rax,[rip+0x23d7897]        # 0x182b2c590
   180754cf9:	48 c7 45 e0 00 45 7d 	mov    QWORD PTR [rbp-0x20],0xffffffffaf7d4500
   180754d00:	af 
   180754d01:	4c 8d 46 0c          	lea    r8,[rsi+0xc]
   180754d05:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754d09:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754d0d:	48 8b cf             	mov    rcx,rdi
   180754d10:	e8 5b 3d af ff       	call   0x180248a70
   180754d15:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754d1c:	00 
   180754d1d:	74 0e                	je     0x180754d2d
   180754d1f:	33 d2                	xor    edx,edx
   180754d21:	48 8b cf             	mov    rcx,rdi
   180754d24:	e8 a7 8d 15 02       	call   0x1828adad0
   180754d29:	84 c0                	test   al,al
   180754d2b:	74 23                	je     0x180754d50
   180754d2d:	48 8d 05 7c 78 3d 02 	lea    rax,[rip+0x23d787c]        # 0x182b2c5b0
   180754d34:	48 c7 45 e0 6e 84 40 	mov    QWORD PTR [rbp-0x20],0xffffffffeb40846e
   180754d3b:	eb 
   180754d3c:	4c 8d 46 10          	lea    r8,[rsi+0x10]
   180754d40:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754d44:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754d48:	48 8b cf             	mov    rcx,rdi
   180754d4b:	e8 60 47 af ff       	call   0x1802494b0
   180754d50:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754d57:	00 
   180754d58:	74 0e                	je     0x180754d68
   180754d5a:	33 d2                	xor    edx,edx
   180754d5c:	48 8b cf             	mov    rcx,rdi
   180754d5f:	e8 6c 8d 15 02       	call   0x1828adad0
   180754d64:	84 c0                	test   al,al
   180754d66:	74 29                	je     0x180754d91
   180754d68:	48 8d 05 61 78 3d 02 	lea    rax,[rip+0x23d7861]        # 0x182b2c5d0
   180754d6f:	c7 45 e0 7a 01 1a 5f 	mov    DWORD PTR [rbp-0x20],0x5f1a017a
   180754d76:	4c 8d 46 14          	lea    r8,[rsi+0x14]
   180754d7a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754d7e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754d82:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754d89:	48 8b cf             	mov    rcx,rdi
   180754d8c:	e8 df 3c af ff       	call   0x180248a70
   180754d91:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754d98:	00 
   180754d99:	74 0e                	je     0x180754da9
   180754d9b:	33 d2                	xor    edx,edx
   180754d9d:	48 8b cf             	mov    rcx,rdi
   180754da0:	e8 2b 8d 15 02       	call   0x1828adad0
   180754da5:	84 c0                	test   al,al
   180754da7:	74 29                	je     0x180754dd2
   180754da9:	48 8d 05 40 78 3d 02 	lea    rax,[rip+0x23d7840]        # 0x182b2c5f0
   180754db0:	c7 45 e0 22 5d 7b 27 	mov    DWORD PTR [rbp-0x20],0x277b5d22
   180754db7:	4c 8d 46 18          	lea    r8,[rsi+0x18]
   180754dbb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754dbf:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754dc3:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754dca:	48 8b cf             	mov    rcx,rdi
   180754dcd:	e8 9e 3c af ff       	call   0x180248a70
   180754dd2:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754dd9:	00 
   180754dda:	74 0e                	je     0x180754dea
   180754ddc:	33 d2                	xor    edx,edx
   180754dde:	48 8b cf             	mov    rcx,rdi
   180754de1:	e8 ea 8c 15 02       	call   0x1828adad0
   180754de6:	84 c0                	test   al,al
   180754de8:	74 23                	je     0x180754e0d
   180754dea:	48 8d 05 1f 78 3d 02 	lea    rax,[rip+0x23d781f]        # 0x182b2c610
   180754df1:	48 c7 45 e0 b5 94 93 	mov    QWORD PTR [rbp-0x20],0xffffffffeb9394b5
   180754df8:	eb 
   180754df9:	4c 8d 46 1c          	lea    r8,[rsi+0x1c]
   180754dfd:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754e01:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754e05:	48 8b cf             	mov    rcx,rdi
   180754e08:	e8 63 3c af ff       	call   0x180248a70
   180754e0d:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754e14:	00 
   180754e15:	74 0e                	je     0x180754e25
   180754e17:	33 d2                	xor    edx,edx
   180754e19:	48 8b cf             	mov    rcx,rdi
   180754e1c:	e8 af 8c 15 02       	call   0x1828adad0
   180754e21:	84 c0                	test   al,al
   180754e23:	74 29                	je     0x180754e4e
   180754e25:	48 8d 05 04 78 3d 02 	lea    rax,[rip+0x23d7804]        # 0x182b2c630
   180754e2c:	c7 45 e0 47 42 56 51 	mov    DWORD PTR [rbp-0x20],0x51564247
   180754e33:	4c 8d 46 20          	lea    r8,[rsi+0x20]
   180754e37:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754e3b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754e3f:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754e46:	48 8b cf             	mov    rcx,rdi
   180754e49:	e8 22 3c af ff       	call   0x180248a70
   180754e4e:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754e55:	00 
   180754e56:	74 0e                	je     0x180754e66
   180754e58:	33 d2                	xor    edx,edx
   180754e5a:	48 8b cf             	mov    rcx,rdi
   180754e5d:	e8 6e 8c 15 02       	call   0x1828adad0
   180754e62:	84 c0                	test   al,al
   180754e64:	74 23                	je     0x180754e89
   180754e66:	48 8d 05 e3 77 3d 02 	lea    rax,[rip+0x23d77e3]        # 0x182b2c650
   180754e6d:	48 c7 45 e0 26 dd af 	mov    QWORD PTR [rbp-0x20],0xffffffffb4afdd26
   180754e74:	b4 
   180754e75:	4c 8d 46 24          	lea    r8,[rsi+0x24]
   180754e79:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754e7d:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754e81:	48 8b cf             	mov    rcx,rdi
   180754e84:	e8 e7 3b af ff       	call   0x180248a70
   180754e89:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754e90:	00 
   180754e91:	74 0e                	je     0x180754ea1
   180754e93:	33 d2                	xor    edx,edx
   180754e95:	48 8b cf             	mov    rcx,rdi
   180754e98:	e8 33 8c 15 02       	call   0x1828adad0
   180754e9d:	84 c0                	test   al,al
   180754e9f:	74 29                	je     0x180754eca
   180754ea1:	48 8d 05 c8 77 3d 02 	lea    rax,[rip+0x23d77c8]        # 0x182b2c670
   180754ea8:	c7 45 e0 0b 03 9e 65 	mov    DWORD PTR [rbp-0x20],0x659e030b
   180754eaf:	4c 8d 46 28          	lea    r8,[rsi+0x28]
   180754eb3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754eb7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754ebb:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754ec2:	48 8b cf             	mov    rcx,rdi
   180754ec5:	e8 a6 3b af ff       	call   0x180248a70
   180754eca:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754ed1:	00 
   180754ed2:	74 0e                	je     0x180754ee2
   180754ed4:	33 d2                	xor    edx,edx
   180754ed6:	48 8b cf             	mov    rcx,rdi
   180754ed9:	e8 f2 8b 15 02       	call   0x1828adad0
   180754ede:	84 c0                	test   al,al
   180754ee0:	74 29                	je     0x180754f0b
   180754ee2:	48 8d 05 97 77 3d 02 	lea    rax,[rip+0x23d7797]        # 0x182b2c680
   180754ee9:	c7 45 e0 71 ca 2a 5c 	mov    DWORD PTR [rbp-0x20],0x5c2aca71
   180754ef0:	4c 8d 46 2c          	lea    r8,[rsi+0x2c]
   180754ef4:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754ef8:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754efc:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754f03:	48 8b cf             	mov    rcx,rdi
   180754f06:	e8 65 3b af ff       	call   0x180248a70
   180754f0b:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754f12:	00 
   180754f13:	74 0e                	je     0x180754f23
   180754f15:	33 d2                	xor    edx,edx
   180754f17:	48 8b cf             	mov    rcx,rdi
   180754f1a:	e8 b1 8b 15 02       	call   0x1828adad0
   180754f1f:	84 c0                	test   al,al
   180754f21:	74 23                	je     0x180754f46
   180754f23:	48 8d 05 6e 77 3d 02 	lea    rax,[rip+0x23d776e]        # 0x182b2c698
   180754f2a:	48 c7 45 e0 2c ce ea 	mov    QWORD PTR [rbp-0x20],0xffffffffaceace2c
   180754f31:	ac 
   180754f32:	4c 8d 46 30          	lea    r8,[rsi+0x30]
   180754f36:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754f3a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754f3e:	48 8b cf             	mov    rcx,rdi
   180754f41:	e8 2a 3b af ff       	call   0x180248a70
   180754f46:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754f4d:	00 
   180754f4e:	74 0e                	je     0x180754f5e
   180754f50:	33 d2                	xor    edx,edx
   180754f52:	48 8b cf             	mov    rcx,rdi
   180754f55:	e8 76 8b 15 02       	call   0x1828adad0
   180754f5a:	84 c0                	test   al,al
   180754f5c:	74 29                	je     0x180754f87
   180754f5e:	48 8d 05 4b 77 3d 02 	lea    rax,[rip+0x23d774b]        # 0x182b2c6b0
   180754f65:	c7 45 e0 19 41 1e 7a 	mov    DWORD PTR [rbp-0x20],0x7a1e4119
   180754f6c:	4c 8d 46 34          	lea    r8,[rsi+0x34]
   180754f70:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754f74:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754f78:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754f7f:	48 8b cf             	mov    rcx,rdi
   180754f82:	e8 e9 3a af ff       	call   0x180248a70
   180754f87:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754f8e:	00 
   180754f8f:	74 0e                	je     0x180754f9f
   180754f91:	33 d2                	xor    edx,edx
   180754f93:	48 8b cf             	mov    rcx,rdi
   180754f96:	e8 35 8b 15 02       	call   0x1828adad0
   180754f9b:	84 c0                	test   al,al
   180754f9d:	74 29                	je     0x180754fc8
   180754f9f:	48 8d 05 32 77 3d 02 	lea    rax,[rip+0x23d7732]        # 0x182b2c6d8
   180754fa6:	c7 45 e0 6c 9f eb 42 	mov    DWORD PTR [rbp-0x20],0x42eb9f6c
   180754fad:	4c 8d 46 38          	lea    r8,[rsi+0x38]
   180754fb1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754fb5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754fb9:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754fc0:	48 8b cf             	mov    rcx,rdi
   180754fc3:	e8 a8 3a af ff       	call   0x180248a70
   180754fc8:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754fcf:	00 
   180754fd0:	74 0e                	je     0x180754fe0
   180754fd2:	33 d2                	xor    edx,edx
   180754fd4:	48 8b cf             	mov    rcx,rdi
   180754fd7:	e8 f4 8a 15 02       	call   0x1828adad0
   180754fdc:	84 c0                	test   al,al
   180754fde:	74 29                	je     0x180755009
   180754fe0:	48 8d 05 19 77 3d 02 	lea    rax,[rip+0x23d7719]        # 0x182b2c700
   180754fe7:	c7 45 e0 27 c1 dd 24 	mov    DWORD PTR [rbp-0x20],0x24ddc127
   180754fee:	4c 8d 46 3c          	lea    r8,[rsi+0x3c]
   180754ff2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754ff6:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754ffa:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755001:	48 8b cf             	mov    rcx,rdi
   180755004:	e8 67 3a af ff       	call   0x180248a70
   180755009:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755010:	00 
   180755011:	74 0e                	je     0x180755021
   180755013:	33 d2                	xor    edx,edx
   180755015:	48 8b cf             	mov    rcx,rdi
   180755018:	e8 b3 8a 15 02       	call   0x1828adad0
   18075501d:	84 c0                	test   al,al
   18075501f:	74 29                	je     0x18075504a
   180755021:	48 8d 05 f0 76 3d 02 	lea    rax,[rip+0x23d76f0]        # 0x182b2c718
   180755028:	c7 45 e0 b0 3f 24 17 	mov    DWORD PTR [rbp-0x20],0x17243fb0
   18075502f:	4c 8d 46 40          	lea    r8,[rsi+0x40]
   180755033:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755037:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075503b:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755042:	48 8b cf             	mov    rcx,rdi
   180755045:	e8 26 3a af ff       	call   0x180248a70
   18075504a:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755051:	00 
   180755052:	74 0e                	je     0x180755062
   180755054:	33 d2                	xor    edx,edx
   180755056:	48 8b cf             	mov    rcx,rdi
   180755059:	e8 72 8a 15 02       	call   0x1828adad0
   18075505e:	84 c0                	test   al,al
   180755060:	74 23                	je     0x180755085
   180755062:	48 8d 05 c7 76 3d 02 	lea    rax,[rip+0x23d76c7]        # 0x182b2c730
   180755069:	48 c7 45 e0 e6 aa b8 	mov    QWORD PTR [rbp-0x20],0xffffffffe8b8aae6
   180755070:	e8 
   180755071:	4c 8d 46 44          	lea    r8,[rsi+0x44]
   180755075:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755079:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075507d:	48 8b cf             	mov    rcx,rdi
   180755080:	e8 2b 44 af ff       	call   0x1802494b0
   180755085:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075508c:	00 
   18075508d:	74 0e                	je     0x18075509d
   18075508f:	33 d2                	xor    edx,edx
   180755091:	48 8b cf             	mov    rcx,rdi
   180755094:	e8 37 8a 15 02       	call   0x1828adad0
   180755099:	84 c0                	test   al,al
   18075509b:	74 29                	je     0x1807550c6
   18075509d:	48 8d 05 a4 76 3d 02 	lea    rax,[rip+0x23d76a4]        # 0x182b2c748
   1807550a4:	c7 45 e0 13 59 23 6e 	mov    DWORD PTR [rbp-0x20],0x6e235913
   1807550ab:	4c 8d 46 48          	lea    r8,[rsi+0x48]
   1807550af:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807550b3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807550b7:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807550be:	48 8b cf             	mov    rcx,rdi
   1807550c1:	e8 aa 39 af ff       	call   0x180248a70
   1807550c6:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807550cd:	00 
   1807550ce:	74 0e                	je     0x1807550de
   1807550d0:	33 d2                	xor    edx,edx
   1807550d2:	48 8b cf             	mov    rcx,rdi
   1807550d5:	e8 f6 89 15 02       	call   0x1828adad0
   1807550da:	84 c0                	test   al,al
   1807550dc:	74 29                	je     0x180755107
   1807550de:	48 8d 05 7b 76 3d 02 	lea    rax,[rip+0x23d767b]        # 0x182b2c760
   1807550e5:	c7 45 e0 d8 65 64 7e 	mov    DWORD PTR [rbp-0x20],0x7e6465d8
   1807550ec:	4c 8d 46 4c          	lea    r8,[rsi+0x4c]
   1807550f0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807550f4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807550f8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807550ff:	48 8b cf             	mov    rcx,rdi
   180755102:	e8 69 39 af ff       	call   0x180248a70
   180755107:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075510e:	00 
   18075510f:	74 0e                	je     0x18075511f
   180755111:	33 d2                	xor    edx,edx
   180755113:	48 8b cf             	mov    rcx,rdi
   180755116:	e8 b5 89 15 02       	call   0x1828adad0
   18075511b:	84 c0                	test   al,al
   18075511d:	74 23                	je     0x180755142
   18075511f:	48 8d 05 5a 76 3d 02 	lea    rax,[rip+0x23d765a]        # 0x182b2c780
   180755126:	48 c7 45 e0 a4 8c 81 	mov    QWORD PTR [rbp-0x20],0xffffffffce818ca4
   18075512d:	ce 
   18075512e:	4c 8d 46 50          	lea    r8,[rsi+0x50]
   180755132:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755136:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075513a:	48 8b cf             	mov    rcx,rdi
   18075513d:	e8 2e 39 af ff       	call   0x180248a70
   180755142:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755149:	00 
   18075514a:	74 0e                	je     0x18075515a
   18075514c:	33 d2                	xor    edx,edx
   18075514e:	48 8b cf             	mov    rcx,rdi
   180755151:	e8 7a 89 15 02       	call   0x1828adad0
   180755156:	84 c0                	test   al,al
   180755158:	74 29                	je     0x180755183
   18075515a:	48 8d 05 3f 76 3d 02 	lea    rax,[rip+0x23d763f]        # 0x182b2c7a0
   180755161:	c7 45 e0 6a f9 f8 04 	mov    DWORD PTR [rbp-0x20],0x4f8f96a
   180755168:	4c 8d 46 54          	lea    r8,[rsi+0x54]
   18075516c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755170:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755174:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075517b:	48 8b cf             	mov    rcx,rdi
   18075517e:	e8 ed 38 af ff       	call   0x180248a70
   180755183:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075518a:	00 
   18075518b:	74 0e                	je     0x18075519b
   18075518d:	33 d2                	xor    edx,edx
   18075518f:	48 8b cf             	mov    rcx,rdi
   180755192:	e8 39 89 15 02       	call   0x1828adad0
   180755197:	84 c0                	test   al,al
   180755199:	74 29                	je     0x1807551c4
   18075519b:	48 8d 05 26 76 3d 02 	lea    rax,[rip+0x23d7626]        # 0x182b2c7c8
   1807551a2:	c7 45 e0 db 89 c0 5e 	mov    DWORD PTR [rbp-0x20],0x5ec089db
   1807551a9:	4c 8d 46 58          	lea    r8,[rsi+0x58]
   1807551ad:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807551b1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807551b5:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807551bc:	48 8b cf             	mov    rcx,rdi
   1807551bf:	e8 ac 38 af ff       	call   0x180248a70
   1807551c4:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807551cb:	00 
   1807551cc:	74 0e                	je     0x1807551dc
   1807551ce:	33 d2                	xor    edx,edx
   1807551d0:	48 8b cf             	mov    rcx,rdi
   1807551d3:	e8 f8 88 15 02       	call   0x1828adad0
   1807551d8:	84 c0                	test   al,al
   1807551da:	74 23                	je     0x1807551ff
   1807551dc:	48 8d 05 15 76 3d 02 	lea    rax,[rip+0x23d7615]        # 0x182b2c7f8
   1807551e3:	48 c7 45 e0 a9 07 25 	mov    QWORD PTR [rbp-0x20],0xfffffffff42507a9
   1807551ea:	f4 
   1807551eb:	4c 8d 46 5c          	lea    r8,[rsi+0x5c]
   1807551ef:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807551f3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807551f7:	48 8b cf             	mov    rcx,rdi
   1807551fa:	e8 71 38 af ff       	call   0x180248a70
   1807551ff:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755206:	00 
   180755207:	74 0e                	je     0x180755217
   180755209:	33 d2                	xor    edx,edx
   18075520b:	48 8b cf             	mov    rcx,rdi
   18075520e:	e8 bd 88 15 02       	call   0x1828adad0
   180755213:	84 c0                	test   al,al
   180755215:	74 23                	je     0x18075523a
   180755217:	48 8d 05 02 76 3d 02 	lea    rax,[rip+0x23d7602]        # 0x182b2c820
   18075521e:	48 c7 45 e0 ea 5d c0 	mov    QWORD PTR [rbp-0x20],0xffffffffe9c05dea
   180755225:	e9 
   180755226:	4c 8d 46 60          	lea    r8,[rsi+0x60]
   18075522a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   18075522e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755232:	48 8b cf             	mov    rcx,rdi
   180755235:	e8 36 38 af ff       	call   0x180248a70
   18075523a:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755241:	00 
   180755242:	74 0e                	je     0x180755252
   180755244:	33 d2                	xor    edx,edx
   180755246:	48 8b cf             	mov    rcx,rdi
   180755249:	e8 82 88 15 02       	call   0x1828adad0
   18075524e:	84 c0                	test   al,al
   180755250:	74 23                	je     0x180755275
   180755252:	48 8d 05 d7 75 3d 02 	lea    rax,[rip+0x23d75d7]        # 0x182b2c830
   180755259:	48 c7 45 e0 4d c5 75 	mov    QWORD PTR [rbp-0x20],0xffffffffd275c54d
   180755260:	d2 
   180755261:	4c 8d 46 64          	lea    r8,[rsi+0x64]
   180755265:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755269:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075526d:	48 8b cf             	mov    rcx,rdi
   180755270:	e8 fb 37 af ff       	call   0x180248a70
   180755275:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075527c:	00 
   18075527d:	74 0e                	je     0x18075528d
   18075527f:	33 d2                	xor    edx,edx
   180755281:	48 8b cf             	mov    rcx,rdi
   180755284:	e8 47 88 15 02       	call   0x1828adad0
   180755289:	84 c0                	test   al,al
   18075528b:	74 29                	je     0x1807552b6
   18075528d:	48 8d 05 bc 75 3d 02 	lea    rax,[rip+0x23d75bc]        # 0x182b2c850
   180755294:	c7 45 e0 da ee 34 7c 	mov    DWORD PTR [rbp-0x20],0x7c34eeda
   18075529b:	4c 8d 46 68          	lea    r8,[rsi+0x68]
   18075529f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807552a3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807552a7:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807552ae:	48 8b cf             	mov    rcx,rdi
   1807552b1:	e8 ba 37 af ff       	call   0x180248a70
   1807552b6:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807552bd:	00 
   1807552be:	74 0e                	je     0x1807552ce
   1807552c0:	33 d2                	xor    edx,edx
   1807552c2:	48 8b cf             	mov    rcx,rdi
   1807552c5:	e8 06 88 15 02       	call   0x1828adad0
   1807552ca:	84 c0                	test   al,al
   1807552cc:	74 23                	je     0x1807552f1
   1807552ce:	48 8d 05 9b 75 3d 02 	lea    rax,[rip+0x23d759b]        # 0x182b2c870
   1807552d5:	48 c7 45 e0 32 83 cb 	mov    QWORD PTR [rbp-0x20],0xfffffffff4cb8332
   1807552dc:	f4 
   1807552dd:	4c 8d 46 6c          	lea    r8,[rsi+0x6c]
   1807552e1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807552e5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807552e9:	48 8b cf             	mov    rcx,rdi
   1807552ec:	e8 7f 37 af ff       	call   0x180248a70
   1807552f1:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807552f8:	00 
   1807552f9:	74 0e                	je     0x180755309
   1807552fb:	33 d2                	xor    edx,edx
   1807552fd:	48 8b cf             	mov    rcx,rdi
   180755300:	e8 cb 87 15 02       	call   0x1828adad0
   180755305:	84 c0                	test   al,al
   180755307:	74 23                	je     0x18075532c
   180755309:	48 8d 05 78 75 3d 02 	lea    rax,[rip+0x23d7578]        # 0x182b2c888
   180755310:	48 c7 45 e0 a0 48 56 	mov    QWORD PTR [rbp-0x20],0xffffffffa05648a0
   180755317:	a0 
   180755318:	4c 8d 46 70          	lea    r8,[rsi+0x70]
   18075531c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755320:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755324:	48 8b cf             	mov    rcx,rdi
   180755327:	e8 44 37 af ff       	call   0x180248a70
   18075532c:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755333:	00 
   180755334:	74 0e                	je     0x180755344
   180755336:	33 d2                	xor    edx,edx
   180755338:	48 8b cf             	mov    rcx,rdi
   18075533b:	e8 90 87 15 02       	call   0x1828adad0
   180755340:	84 c0                	test   al,al
   180755342:	74 23                	je     0x180755367
   180755344:	48 8d 05 55 75 3d 02 	lea    rax,[rip+0x23d7555]        # 0x182b2c8a0
   18075534b:	48 c7 45 e0 40 74 ba 	mov    QWORD PTR [rbp-0x20],0xffffffffc7ba7440
   180755352:	c7 
   180755353:	4c 8d 46 74          	lea    r8,[rsi+0x74]
   180755357:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   18075535b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075535f:	48 8b cf             	mov    rcx,rdi
   180755362:	e8 09 37 af ff       	call   0x180248a70
   180755367:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075536e:	00 
   18075536f:	74 0e                	je     0x18075537f
   180755371:	33 d2                	xor    edx,edx
   180755373:	48 8b cf             	mov    rcx,rdi
   180755376:	e8 55 87 15 02       	call   0x1828adad0
   18075537b:	84 c0                	test   al,al
   18075537d:	74 23                	je     0x1807553a2
   18075537f:	48 8d 05 3a 75 3d 02 	lea    rax,[rip+0x23d753a]        # 0x182b2c8c0
   180755386:	48 c7 45 e0 4a 1b 99 	mov    QWORD PTR [rbp-0x20],0xffffffff93991b4a
   18075538d:	93 
   18075538e:	4c 8d 46 78          	lea    r8,[rsi+0x78]
   180755392:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755396:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075539a:	48 8b cf             	mov    rcx,rdi
   18075539d:	e8 ce 36 af ff       	call   0x180248a70
   1807553a2:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807553a9:	00 
   1807553aa:	74 0e                	je     0x1807553ba
   1807553ac:	33 d2                	xor    edx,edx
   1807553ae:	48 8b cf             	mov    rcx,rdi
   1807553b1:	e8 1a 87 15 02       	call   0x1828adad0
   1807553b6:	84 c0                	test   al,al
   1807553b8:	74 29                	je     0x1807553e3
   1807553ba:	48 8d 05 0f 75 3d 02 	lea    rax,[rip+0x23d750f]        # 0x182b2c8d0
   1807553c1:	c7 45 e0 83 f4 58 32 	mov    DWORD PTR [rbp-0x20],0x3258f483
   1807553c8:	4c 8d 46 7c          	lea    r8,[rsi+0x7c]
   1807553cc:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807553d0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807553d4:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807553db:	48 8b cf             	mov    rcx,rdi
   1807553de:	e8 8d 36 af ff       	call   0x180248a70
   1807553e3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807553ea:	00 
   1807553eb:	74 0e                	je     0x1807553fb
   1807553ed:	33 d2                	xor    edx,edx
   1807553ef:	48 8b cf             	mov    rcx,rdi
   1807553f2:	e8 d9 86 15 02       	call   0x1828adad0
   1807553f7:	84 c0                	test   al,al
   1807553f9:	74 26                	je     0x180755421
   1807553fb:	48 8d 05 e6 74 3d 02 	lea    rax,[rip+0x23d74e6]        # 0x182b2c8e8
   180755402:	48 c7 45 e0 03 2d 25 	mov    QWORD PTR [rbp-0x20],0xffffffff8d252d03
   180755409:	8d 
   18075540a:	4c 8d 86 80 00 00 00 	lea    r8,[rsi+0x80]
   180755411:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755415:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755419:	48 8b cf             	mov    rcx,rdi
   18075541c:	e8 4f 36 af ff       	call   0x180248a70
   180755421:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755428:	00 
   180755429:	74 0e                	je     0x180755439
   18075542b:	33 d2                	xor    edx,edx
   18075542d:	48 8b cf             	mov    rcx,rdi
   180755430:	e8 9b 86 15 02       	call   0x1828adad0
   180755435:	84 c0                	test   al,al
   180755437:	74 26                	je     0x18075545f
   180755439:	48 8d 05 c0 74 3d 02 	lea    rax,[rip+0x23d74c0]        # 0x182b2c900
   180755440:	48 c7 45 e0 2c 33 f7 	mov    QWORD PTR [rbp-0x20],0xffffffffd3f7332c
   180755447:	d3 
   180755448:	4c 8d 86 84 00 00 00 	lea    r8,[rsi+0x84]
   18075544f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755453:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755457:	48 8b cf             	mov    rcx,rdi
   18075545a:	e8 11 36 af ff       	call   0x180248a70
   18075545f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755466:	00 
   180755467:	74 0e                	je     0x180755477
   180755469:	33 d2                	xor    edx,edx
   18075546b:	48 8b cf             	mov    rcx,rdi
   18075546e:	e8 5d 86 15 02       	call   0x1828adad0
   180755473:	84 c0                	test   al,al
   180755475:	74 2c                	je     0x1807554a3
   180755477:	48 8d 05 aa 74 3d 02 	lea    rax,[rip+0x23d74aa]        # 0x182b2c928
   18075547e:	c7 45 e0 ba 87 56 16 	mov    DWORD PTR [rbp-0x20],0x165687ba
   180755485:	4c 8d 86 88 00 00 00 	lea    r8,[rsi+0x88]
   18075548c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755490:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755494:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075549b:	48 8b cf             	mov    rcx,rdi
   18075549e:	e8 cd 35 af ff       	call   0x180248a70
   1807554a3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807554aa:	00 
   1807554ab:	74 0e                	je     0x1807554bb
   1807554ad:	33 d2                	xor    edx,edx
   1807554af:	48 8b cf             	mov    rcx,rdi
   1807554b2:	e8 19 86 15 02       	call   0x1828adad0
   1807554b7:	84 c0                	test   al,al
   1807554b9:	74 2c                	je     0x1807554e7
   1807554bb:	48 8d 05 7e 74 3d 02 	lea    rax,[rip+0x23d747e]        # 0x182b2c940
   1807554c2:	c7 45 e0 c4 f8 02 67 	mov    DWORD PTR [rbp-0x20],0x6702f8c4
   1807554c9:	4c 8d 86 8c 00 00 00 	lea    r8,[rsi+0x8c]
   1807554d0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807554d4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807554d8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807554df:	48 8b cf             	mov    rcx,rdi
   1807554e2:	e8 89 35 af ff       	call   0x180248a70
   1807554e7:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807554ee:	00 
   1807554ef:	74 0e                	je     0x1807554ff
   1807554f1:	33 d2                	xor    edx,edx
   1807554f3:	48 8b cf             	mov    rcx,rdi
   1807554f6:	e8 d5 85 15 02       	call   0x1828adad0
   1807554fb:	84 c0                	test   al,al
   1807554fd:	74 26                	je     0x180755525
   1807554ff:	48 8d 05 52 74 3d 02 	lea    rax,[rip+0x23d7452]        # 0x182b2c958
   180755506:	48 c7 45 e0 3b 86 fa 	mov    QWORD PTR [rbp-0x20],0xffffffffddfa863b
   18075550d:	dd 
   18075550e:	4c 8d 86 90 00 00 00 	lea    r8,[rsi+0x90]
   180755515:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755519:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075551d:	48 8b cf             	mov    rcx,rdi
   180755520:	e8 8b 3f af ff       	call   0x1802494b0
   180755525:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075552c:	00 
   18075552d:	74 0e                	je     0x18075553d
   18075552f:	33 d2                	xor    edx,edx
   180755531:	48 8b cf             	mov    rcx,rdi
   180755534:	e8 97 85 15 02       	call   0x1828adad0
   180755539:	84 c0                	test   al,al
   18075553b:	74 26                	je     0x180755563
   18075553d:	48 8d 05 24 74 3d 02 	lea    rax,[rip+0x23d7424]        # 0x182b2c968
   180755544:	48 c7 45 e0 91 22 21 	mov    QWORD PTR [rbp-0x20],0xffffffffa3212291
   18075554b:	a3 
   18075554c:	4c 8d 86 91 00 00 00 	lea    r8,[rsi+0x91]
   180755553:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755557:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075555b:	48 8b cf             	mov    rcx,rdi
   18075555e:	e8 4d 3f af ff       	call   0x1802494b0
   180755563:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075556a:	00 
   18075556b:	74 0e                	je     0x18075557b
   18075556d:	33 d2                	xor    edx,edx
   18075556f:	48 8b cf             	mov    rcx,rdi
   180755572:	e8 59 85 15 02       	call   0x1828adad0
   180755577:	84 c0                	test   al,al
   180755579:	74 2c                	je     0x1807555a7
   18075557b:	48 8d 05 fe 73 3d 02 	lea    rax,[rip+0x23d73fe]        # 0x182b2c980
   180755582:	c7 45 e0 d1 fe 9a 30 	mov    DWORD PTR [rbp-0x20],0x309afed1
   180755589:	4c 8d 86 94 00 00 00 	lea    r8,[rsi+0x94]
   180755590:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755594:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755598:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075559f:	48 8b cf             	mov    rcx,rdi
   1807555a2:	e8 c9 34 af ff       	call   0x180248a70
   1807555a7:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807555ae:	00 
   1807555af:	74 0e                	je     0x1807555bf
   1807555b1:	33 d2                	xor    edx,edx
   1807555b3:	48 8b cf             	mov    rcx,rdi
   1807555b6:	e8 15 85 15 02       	call   0x1828adad0
   1807555bb:	84 c0                	test   al,al
   1807555bd:	74 26                	je     0x1807555e5
   1807555bf:	48 8d 05 ca 73 3d 02 	lea    rax,[rip+0x23d73ca]        # 0x182b2c990
   1807555c6:	48 c7 45 e0 6e 1d c5 	mov    QWORD PTR [rbp-0x20],0xffffffff87c51d6e
   1807555cd:	87 
   1807555ce:	4c 8d 86 98 00 00 00 	lea    r8,[rsi+0x98]
   1807555d5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807555d9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807555dd:	48 8b cf             	mov    rcx,rdi
   1807555e0:	e8 8b 34 af ff       	call   0x180248a70
   1807555e5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807555ec:	00 
   1807555ed:	74 0e                	je     0x1807555fd
   1807555ef:	33 d2                	xor    edx,edx
   1807555f1:	48 8b cf             	mov    rcx,rdi
   1807555f4:	e8 d7 84 15 02       	call   0x1828adad0
   1807555f9:	84 c0                	test   al,al
   1807555fb:	74 26                	je     0x180755623
   1807555fd:	48 8d 05 ac 73 3d 02 	lea    rax,[rip+0x23d73ac]        # 0x182b2c9b0
   180755604:	48 c7 45 e0 f7 7a 4c 	mov    QWORD PTR [rbp-0x20],0xffffffffa54c7af7
   18075560b:	a5 
   18075560c:	4c 8d 86 9c 00 00 00 	lea    r8,[rsi+0x9c]
   180755613:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755617:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075561b:	48 8b cf             	mov    rcx,rdi
   18075561e:	e8 4d 34 af ff       	call   0x180248a70
   180755623:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075562a:	00 
   18075562b:	74 0e                	je     0x18075563b
   18075562d:	33 d2                	xor    edx,edx
   18075562f:	48 8b cf             	mov    rcx,rdi
   180755632:	e8 99 84 15 02       	call   0x1828adad0
   180755637:	84 c0                	test   al,al
   180755639:	74 26                	je     0x180755661
   18075563b:	48 8d 05 7e 73 3d 02 	lea    rax,[rip+0x23d737e]        # 0x182b2c9c0
   180755642:	48 c7 45 e0 46 a3 79 	mov    QWORD PTR [rbp-0x20],0xfffffffff879a346
   180755649:	f8 
   18075564a:	4c 8d 86 a0 00 00 00 	lea    r8,[rsi+0xa0]
   180755651:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755655:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755659:	48 8b cf             	mov    rcx,rdi
   18075565c:	e8 4f 3e af ff       	call   0x1802494b0
   180755661:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755668:	00 
   180755669:	74 0e                	je     0x180755679
   18075566b:	33 d2                	xor    edx,edx
   18075566d:	48 8b cf             	mov    rcx,rdi
   180755670:	e8 5b 84 15 02       	call   0x1828adad0
   180755675:	84 c0                	test   al,al
   180755677:	74 2c                	je     0x1807556a5
   180755679:	48 8d 05 50 73 3d 02 	lea    rax,[rip+0x23d7350]        # 0x182b2c9d0
   180755680:	c7 45 e0 d8 db e7 66 	mov    DWORD PTR [rbp-0x20],0x66e7dbd8
   180755687:	4c 8d 86 a1 00 00 00 	lea    r8,[rsi+0xa1]
   18075568e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755692:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755696:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075569d:	48 8b cf             	mov    rcx,rdi
   1807556a0:	e8 0b 3e af ff       	call   0x1802494b0
   1807556a5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807556ac:	00 
   1807556ad:	74 0e                	je     0x1807556bd
   1807556af:	33 d2                	xor    edx,edx
   1807556b1:	48 8b cf             	mov    rcx,rdi
   1807556b4:	e8 17 84 15 02       	call   0x1828adad0
   1807556b9:	84 c0                	test   al,al
   1807556bb:	74 26                	je     0x1807556e3
   1807556bd:	48 8d 05 1c 73 3d 02 	lea    rax,[rip+0x23d731c]        # 0x182b2c9e0
   1807556c4:	48 c7 45 e0 8b 7c 8c 	mov    QWORD PTR [rbp-0x20],0xfffffffff68c7c8b
   1807556cb:	f6 
   1807556cc:	4c 8d 86 a4 00 00 00 	lea    r8,[rsi+0xa4]
   1807556d3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807556d7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807556db:	48 8b cf             	mov    rcx,rdi
   1807556de:	e8 bd 32 af ff       	call   0x1802489a0
   1807556e3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807556ea:	00 
   1807556eb:	74 0e                	je     0x1807556fb
   1807556ed:	33 d2                	xor    edx,edx
   1807556ef:	48 8b cf             	mov    rcx,rdi
   1807556f2:	e8 d9 83 15 02       	call   0x1828adad0
   1807556f7:	84 c0                	test   al,al
   1807556f9:	74 2c                	je     0x180755727
   1807556fb:	48 8d 05 f6 72 3d 02 	lea    rax,[rip+0x23d72f6]        # 0x182b2c9f8
   180755702:	c7 45 e0 b8 9a 4e 23 	mov    DWORD PTR [rbp-0x20],0x234e9ab8
   180755709:	4c 8d 86 a8 00 00 00 	lea    r8,[rsi+0xa8]
   180755710:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755714:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755718:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075571f:	48 8b cf             	mov    rcx,rdi
   180755722:	e8 49 33 af ff       	call   0x180248a70
   180755727:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075572e:	00 
   18075572f:	74 0e                	je     0x18075573f
   180755731:	33 d2                	xor    edx,edx
   180755733:	48 8b cf             	mov    rcx,rdi
   180755736:	e8 95 83 15 02       	call   0x1828adad0
   18075573b:	84 c0                	test   al,al
   18075573d:	74 26                	je     0x180755765
   18075573f:	48 8d 05 ca 72 3d 02 	lea    rax,[rip+0x23d72ca]        # 0x182b2ca10
   180755746:	48 c7 45 e0 7f a8 5a 	mov    QWORD PTR [rbp-0x20],0xfffffffff45aa87f
   18075574d:	f4 
   18075574e:	4c 8d 86 ac 00 00 00 	lea    r8,[rsi+0xac]
   180755755:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755759:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075575d:	48 8b cf             	mov    rcx,rdi
   180755760:	e8 0b 33 af ff       	call   0x180248a70
   180755765:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075576c:	00 
   18075576d:	74 0e                	je     0x18075577d
   18075576f:	33 d2                	xor    edx,edx
   180755771:	48 8b cf             	mov    rcx,rdi
   180755774:	e8 57 83 15 02       	call   0x1828adad0
   180755779:	84 c0                	test   al,al
   18075577b:	74 2c                	je     0x1807557a9
   18075577d:	48 8d 05 9c 72 3d 02 	lea    rax,[rip+0x23d729c]        # 0x182b2ca20
   180755784:	c7 45 e0 6c cc 86 5d 	mov    DWORD PTR [rbp-0x20],0x5d86cc6c
   18075578b:	4c 8d 86 b0 00 00 00 	lea    r8,[rsi+0xb0]
   180755792:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755796:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075579a:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807557a1:	48 8b cf             	mov    rcx,rdi
   1807557a4:	e8 c7 32 af ff       	call   0x180248a70
   1807557a9:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807557b0:	00 
   1807557b1:	74 0e                	je     0x1807557c1
   1807557b3:	33 d2                	xor    edx,edx
   1807557b5:	48 8b cf             	mov    rcx,rdi
   1807557b8:	e8 13 83 15 02       	call   0x1828adad0
   1807557bd:	84 c0                	test   al,al
   1807557bf:	74 2c                	je     0x1807557ed
   1807557c1:	48 8d 05 70 72 3d 02 	lea    rax,[rip+0x23d7270]        # 0x182b2ca38
   1807557c8:	c7 45 e0 98 0d 6e 5c 	mov    DWORD PTR [rbp-0x20],0x5c6e0d98
   1807557cf:	4c 8d 86 b4 00 00 00 	lea    r8,[rsi+0xb4]
   1807557d6:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807557da:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807557de:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807557e5:	48 8b cf             	mov    rcx,rdi
   1807557e8:	e8 83 32 af ff       	call   0x180248a70
   1807557ed:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807557f4:	00 
   1807557f5:	74 0e                	je     0x180755805
   1807557f7:	33 d2                	xor    edx,edx
   1807557f9:	48 8b cf             	mov    rcx,rdi
   1807557fc:	e8 cf 82 15 02       	call   0x1828adad0
   180755801:	84 c0                	test   al,al
   180755803:	74 2c                	je     0x180755831
   180755805:	48 8d 05 44 72 3d 02 	lea    rax,[rip+0x23d7244]        # 0x182b2ca50
   18075580c:	c7 45 e0 d7 30 de 08 	mov    DWORD PTR [rbp-0x20],0x8de30d7
   180755813:	4c 8d 86 b8 00 00 00 	lea    r8,[rsi+0xb8]
   18075581a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   18075581e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755822:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755829:	48 8b cf             	mov    rcx,rdi
   18075582c:	e8 3f 32 af ff       	call   0x180248a70
   180755831:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755838:	00 
   180755839:	74 0e                	je     0x180755849
   18075583b:	33 d2                	xor    edx,edx
   18075583d:	48 8b cf             	mov    rcx,rdi
   180755840:	e8 8b 82 15 02       	call   0x1828adad0
   180755845:	84 c0                	test   al,al
   180755847:	74 26                	je     0x18075586f
   180755849:	48 8d 05 20 72 3d 02 	lea    rax,[rip+0x23d7220]        # 0x182b2ca70
   180755850:	48 c7 45 e0 99 43 d8 	mov    QWORD PTR [rbp-0x20],0xffffffff9ed84399
   180755857:	9e 
   180755858:	4c 8d 86 bc 00 00 00 	lea    r8,[rsi+0xbc]
   18075585f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755863:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755867:	48 8b cf             	mov    rcx,rdi
   18075586a:	e8 01 32 af ff       	call   0x180248a70
   18075586f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755876:	00 
   180755877:	74 0e                	je     0x180755887
   180755879:	33 d2                	xor    edx,edx
   18075587b:	48 8b cf             	mov    rcx,rdi
   18075587e:	e8 4d 82 15 02       	call   0x1828adad0
   180755883:	84 c0                	test   al,al
   180755885:	74 26                	je     0x1807558ad
   180755887:	48 8d 05 02 72 3d 02 	lea    rax,[rip+0x23d7202]        # 0x182b2ca90
   18075588e:	48 c7 45 e0 f7 44 d0 	mov    QWORD PTR [rbp-0x20],0xffffffffd6d044f7
   180755895:	d6 
   180755896:	4c 8d 86 c0 00 00 00 	lea    r8,[rsi+0xc0]
   18075589d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807558a1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807558a5:	48 8b cf             	mov    rcx,rdi
   1807558a8:	e8 c3 31 af ff       	call   0x180248a70
   1807558ad:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807558b4:	00 
   1807558b5:	74 0e                	je     0x1807558c5
   1807558b7:	33 d2                	xor    edx,edx
   1807558b9:	48 8b cf             	mov    rcx,rdi
   1807558bc:	e8 0f 82 15 02       	call   0x1828adad0
   1807558c1:	84 c0                	test   al,al
   1807558c3:	74 2c                	je     0x1807558f1
   1807558c5:	48 8d 05 dc 71 3d 02 	lea    rax,[rip+0x23d71dc]        # 0x182b2caa8
   1807558cc:	c7 45 e0 0d 03 17 5c 	mov    DWORD PTR [rbp-0x20],0x5c17030d
   1807558d3:	4c 8d 86 c4 00 00 00 	lea    r8,[rsi+0xc4]
   1807558da:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807558de:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807558e2:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807558e9:	48 8b cf             	mov    rcx,rdi
   1807558ec:	e8 7f 31 af ff       	call   0x180248a70
   1807558f1:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807558f8:	00 
   1807558f9:	74 0e                	je     0x180755909
   1807558fb:	33 d2                	xor    edx,edx
   1807558fd:	48 8b cf             	mov    rcx,rdi
   180755900:	e8 cb 81 15 02       	call   0x1828adad0
   180755905:	84 c0                	test   al,al
   180755907:	74 26                	je     0x18075592f
   180755909:	48 8d 05 b0 71 3d 02 	lea    rax,[rip+0x23d71b0]        # 0x182b2cac0
   180755910:	48 c7 45 e0 28 0a 83 	mov    QWORD PTR [rbp-0x20],0xffffffffa5830a28
   180755917:	a5 
   180755918:	4c 8d 86 c8 00 00 00 	lea    r8,[rsi+0xc8]
   18075591f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755923:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755927:	48 8b cf             	mov    rcx,rdi
   18075592a:	e8 41 31 af ff       	call   0x180248a70
   18075592f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755936:	00 
   180755937:	74 0e                	je     0x180755947
   180755939:	33 d2                	xor    edx,edx
   18075593b:	48 8b cf             	mov    rcx,rdi
   18075593e:	e8 8d 81 15 02       	call   0x1828adad0
   180755943:	84 c0                	test   al,al
   180755945:	74 2c                	je     0x180755973
   180755947:	48 8d 05 82 71 3d 02 	lea    rax,[rip+0x23d7182]        # 0x182b2cad0
   18075594e:	c7 45 e0 a8 c2 8a 14 	mov    DWORD PTR [rbp-0x20],0x148ac2a8
   180755955:	4c 8d 86 cc 00 00 00 	lea    r8,[rsi+0xcc]
   18075595c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755960:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755964:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075596b:	48 8b cf             	mov    rcx,rdi
   18075596e:	e8 fd 30 af ff       	call   0x180248a70
   180755973:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075597a:	00 
   18075597b:	74 0e                	je     0x18075598b
   18075597d:	33 d2                	xor    edx,edx
   18075597f:	48 8b cf             	mov    rcx,rdi
   180755982:	e8 49 81 15 02       	call   0x1828adad0
   180755987:	84 c0                	test   al,al
   180755989:	74 2c                	je     0x1807559b7
   18075598b:	48 8d 05 4e 71 3d 02 	lea    rax,[rip+0x23d714e]        # 0x182b2cae0
   180755992:	c7 45 e0 96 2a d1 11 	mov    DWORD PTR [rbp-0x20],0x11d12a96
   180755999:	4c 8d 86 d0 00 00 00 	lea    r8,[rsi+0xd0]
   1807559a0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807559a4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807559a8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807559af:	48 8b cf             	mov    rcx,rdi
   1807559b2:	e8 b9 30 af ff       	call   0x180248a70
   1807559b7:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807559be:	00 
   1807559bf:	74 0e                	je     0x1807559cf
   1807559c1:	33 d2                	xor    edx,edx
   1807559c3:	48 8b cf             	mov    rcx,rdi
   1807559c6:	e8 05 81 15 02       	call   0x1828adad0
   1807559cb:	84 c0                	test   al,al
   1807559cd:	74 26                	je     0x1807559f5
   1807559cf:	48 8d 05 22 71 3d 02 	lea    rax,[rip+0x23d7122]        # 0x182b2caf8
   1807559d6:	48 c7 45 e0 ac 37 db 	mov    QWORD PTR [rbp-0x20],0xffffffff9cdb37ac
   1807559dd:	9c 
   1807559de:	4c 8d 86 d4 00 00 00 	lea    r8,[rsi+0xd4]
   1807559e5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807559e9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807559ed:	48 8b cf             	mov    rcx,rdi
   1807559f0:	e8 7b 30 af ff       	call   0x180248a70
   1807559f5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807559fc:	00 
   1807559fd:	74 0e                	je     0x180755a0d
   1807559ff:	33 d2                	xor    edx,edx
   180755a01:	48 8b cf             	mov    rcx,rdi
   180755a04:	e8 c7 80 15 02       	call   0x1828adad0
   180755a09:	84 c0                	test   al,al
   180755a0b:	74 26                	je     0x180755a33
   180755a0d:	48 8d 05 f4 70 3d 02 	lea    rax,[rip+0x23d70f4]        # 0x182b2cb08
   180755a14:	48 c7 45 e0 90 84 50 	mov    QWORD PTR [rbp-0x20],0xffffffff84508490
   180755a1b:	84 
   180755a1c:	4c 8d 86 d8 00 00 00 	lea    r8,[rsi+0xd8]
   180755a23:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755a27:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755a2b:	48 8b cf             	mov    rcx,rdi
   180755a2e:	e8 3d 30 af ff       	call   0x180248a70
   180755a33:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755a3a:	00 
   180755a3b:	74 0e                	je     0x180755a4b
   180755a3d:	33 d2                	xor    edx,edx
   180755a3f:	48 8b cf             	mov    rcx,rdi
   180755a42:	e8 89 80 15 02       	call   0x1828adad0
   180755a47:	84 c0                	test   al,al
   180755a49:	74 2c                	je     0x180755a77
   180755a4b:	48 8d 05 ce 70 3d 02 	lea    rax,[rip+0x23d70ce]        # 0x182b2cb20
   180755a52:	c7 45 e0 76 0a 07 0f 	mov    DWORD PTR [rbp-0x20],0xf070a76
   180755a59:	4c 8d 86 dc 00 00 00 	lea    r8,[rsi+0xdc]
   180755a60:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755a64:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755a68:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755a6f:	48 8b cf             	mov    rcx,rdi
   180755a72:	e8 f9 2f af ff       	call   0x180248a70
   180755a77:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755a7e:	00 
   180755a7f:	74 0e                	je     0x180755a8f
   180755a81:	33 d2                	xor    edx,edx
   180755a83:	48 8b cf             	mov    rcx,rdi
   180755a86:	e8 45 80 15 02       	call   0x1828adad0
   180755a8b:	84 c0                	test   al,al
   180755a8d:	74 26                	je     0x180755ab5
   180755a8f:	48 8d 05 a2 70 3d 02 	lea    rax,[rip+0x23d70a2]        # 0x182b2cb38
   180755a96:	48 c7 45 e0 8f 1b 2f 	mov    QWORD PTR [rbp-0x20],0xffffffffc12f1b8f
   180755a9d:	c1 
   180755a9e:	4c 8d 86 e0 00 00 00 	lea    r8,[rsi+0xe0]
   180755aa5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755aa9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755aad:	48 8b cf             	mov    rcx,rdi
   180755ab0:	e8 bb 2f af ff       	call   0x180248a70
   180755ab5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755abc:	00 
   180755abd:	74 0e                	je     0x180755acd
   180755abf:	33 d2                	xor    edx,edx
   180755ac1:	48 8b cf             	mov    rcx,rdi
   180755ac4:	e8 07 80 15 02       	call   0x1828adad0
   180755ac9:	84 c0                	test   al,al
   180755acb:	74 2c                	je     0x180755af9
   180755acd:	48 8d 05 84 70 3d 02 	lea    rax,[rip+0x23d7084]        # 0x182b2cb58
   180755ad4:	c7 45 e0 52 ab 43 19 	mov    DWORD PTR [rbp-0x20],0x1943ab52
   180755adb:	4c 8d 86 e4 00 00 00 	lea    r8,[rsi+0xe4]
   180755ae2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755ae6:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755aea:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755af1:	48 8b cf             	mov    rcx,rdi
   180755af4:	e8 a7 2e af ff       	call   0x1802489a0
   180755af9:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755b00:	00 
   180755b01:	74 0e                	je     0x180755b11
   180755b03:	33 d2                	xor    edx,edx
   180755b05:	48 8b cf             	mov    rcx,rdi
   180755b08:	e8 c3 7f 15 02       	call   0x1828adad0
   180755b0d:	84 c0                	test   al,al
   180755b0f:	74 2c                	je     0x180755b3d
   180755b11:	48 8d 05 58 70 3d 02 	lea    rax,[rip+0x23d7058]        # 0x182b2cb70
   180755b18:	c7 45 e0 91 8f 94 7c 	mov    DWORD PTR [rbp-0x20],0x7c948f91
   180755b1f:	4c 8d 86 e8 00 00 00 	lea    r8,[rsi+0xe8]
   180755b26:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755b2a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755b2e:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755b35:	48 8b cf             	mov    rcx,rdi
   180755b38:	e8 63 2e af ff       	call   0x1802489a0
   180755b3d:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755b44:	00 
   180755b45:	74 0e                	je     0x180755b55
   180755b47:	33 d2                	xor    edx,edx
   180755b49:	48 8b cf             	mov    rcx,rdi
   180755b4c:	e8 7f 7f 15 02       	call   0x1828adad0
   180755b51:	84 c0                	test   al,al
   180755b53:	74 2c                	je     0x180755b81
   180755b55:	48 8d 05 2c 70 3d 02 	lea    rax,[rip+0x23d702c]        # 0x182b2cb88
   180755b5c:	c7 45 e0 77 0b 53 0d 	mov    DWORD PTR [rbp-0x20],0xd530b77
   180755b63:	4c 8d 86 ec 00 00 00 	lea    r8,[rsi+0xec]
   180755b6a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755b6e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755b72:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755b79:	48 8b cf             	mov    rcx,rdi
   180755b7c:	e8 1f 2e af ff       	call   0x1802489a0
   180755b81:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755b88:	00 
   180755b89:	74 0e                	je     0x180755b99
   180755b8b:	33 d2                	xor    edx,edx
   180755b8d:	48 8b cf             	mov    rcx,rdi
   180755b90:	e8 3b 7f 15 02       	call   0x1828adad0
   180755b95:	84 c0                	test   al,al
   180755b97:	74 26                	je     0x180755bbf
   180755b99:	48 8d 05 00 70 3d 02 	lea    rax,[rip+0x23d7000]        # 0x182b2cba0
   180755ba0:	48 c7 45 e0 d4 2e b9 	mov    QWORD PTR [rbp-0x20],0xffffffffc9b92ed4
   180755ba7:	c9 
   180755ba8:	4c 8d 86 f0 00 00 00 	lea    r8,[rsi+0xf0]
   180755baf:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755bb3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755bb7:	48 8b cf             	mov    rcx,rdi
   180755bba:	e8 e1 2d af ff       	call   0x1802489a0
   180755bbf:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755bc6:	00 
   180755bc7:	74 0e                	je     0x180755bd7
   180755bc9:	33 d2                	xor    edx,edx
   180755bcb:	48 8b cf             	mov    rcx,rdi
   180755bce:	e8 fd 7e 15 02       	call   0x1828adad0
   180755bd3:	84 c0                	test   al,al
   180755bd5:	74 26                	je     0x180755bfd
   180755bd7:	48 8d 05 da 6f 3d 02 	lea    rax,[rip+0x23d6fda]        # 0x182b2cbb8
   180755bde:	48 c7 45 e0 f6 6b e0 	mov    QWORD PTR [rbp-0x20],0xffffffff9fe06bf6
   180755be5:	9f 
   180755be6:	4c 8d 86 f4 00 00 00 	lea    r8,[rsi+0xf4]
   180755bed:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755bf1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755bf5:	48 8b cf             	mov    rcx,rdi
   180755bf8:	e8 a3 2d af ff       	call   0x1802489a0
   180755bfd:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755c04:	00 
   180755c05:	74 0e                	je     0x180755c15
   180755c07:	33 d2                	xor    edx,edx
   180755c09:	48 8b cf             	mov    rcx,rdi
   180755c0c:	e8 bf 7e 15 02       	call   0x1828adad0
   180755c11:	84 c0                	test   al,al
   180755c13:	74 26                	je     0x180755c3b
   180755c15:	48 8d 05 b4 6f 3d 02 	lea    rax,[rip+0x23d6fb4]        # 0x182b2cbd0
   180755c1c:	48 c7 45 e0 d5 25 5e 	mov    QWORD PTR [rbp-0x20],0xfffffffffc5e25d5
   180755c23:	fc 
   180755c24:	4c 8d 86 f8 00 00 00 	lea    r8,[rsi+0xf8]
   180755c2b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755c2f:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755c33:	48 8b cf             	mov    rcx,rdi
   180755c36:	e8 35 2e af ff       	call   0x180248a70
   180755c3b:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755c42:	00 
   180755c43:	74 0e                	je     0x180755c53
   180755c45:	33 d2                	xor    edx,edx
   180755c47:	48 8b cf             	mov    rcx,rdi
   180755c4a:	e8 81 7e 15 02       	call   0x1828adad0
   180755c4f:	84 c0                	test   al,al
   180755c51:	74 2c                	je     0x180755c7f
   180755c53:	48 8d 05 8e 6f 3d 02 	lea    rax,[rip+0x23d6f8e]        # 0x182b2cbe8
   180755c5a:	c7 45 e0 4e cf 1a 22 	mov    DWORD PTR [rbp-0x20],0x221acf4e
   180755c61:	4c 8d 86 fc 00 00 00 	lea    r8,[rsi+0xfc]
   180755c68:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755c6c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755c70:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755c77:	48 8b cf             	mov    rcx,rdi
   180755c7a:	e8 f1 2d af ff       	call   0x180248a70
   180755c7f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755c86:	00 
   180755c87:	74 0e                	je     0x180755c97
   180755c89:	33 d2                	xor    edx,edx
   180755c8b:	48 8b cf             	mov    rcx,rdi
   180755c8e:	e8 3d 7e 15 02       	call   0x1828adad0
   180755c93:	84 c0                	test   al,al
   180755c95:	74 2c                	je     0x180755cc3
   180755c97:	48 8d 05 5a 6f 3d 02 	lea    rax,[rip+0x23d6f5a]        # 0x182b2cbf8
   180755c9e:	c7 45 e0 52 bf 33 69 	mov    DWORD PTR [rbp-0x20],0x6933bf52
   180755ca5:	4c 8d 86 00 01 00 00 	lea    r8,[rsi+0x100]
   180755cac:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755cb0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755cb4:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755cbb:	48 8b cf             	mov    rcx,rdi
   180755cbe:	e8 ad 2d af ff       	call   0x180248a70
   180755cc3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755cca:	00 
   180755ccb:	74 0e                	je     0x180755cdb
   180755ccd:	33 d2                	xor    edx,edx
   180755ccf:	48 8b cf             	mov    rcx,rdi
   180755cd2:	e8 f9 7d 15 02       	call   0x1828adad0
   180755cd7:	84 c0                	test   al,al
   180755cd9:	74 2c                	je     0x180755d07
   180755cdb:	48 8d 05 2e 6f 3d 02 	lea    rax,[rip+0x23d6f2e]        # 0x182b2cc10
   180755ce2:	c7 45 e0 88 0e 7f 46 	mov    DWORD PTR [rbp-0x20],0x467f0e88
   180755ce9:	4c 8d 86 04 01 00 00 	lea    r8,[rsi+0x104]
   180755cf0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755cf4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755cf8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755cff:	48 8b cf             	mov    rcx,rdi
   180755d02:	e8 a9 37 af ff       	call   0x1802494b0
   180755d07:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755d0e:	00 
   180755d0f:	74 0e                	je     0x180755d1f
   180755d11:	33 d2                	xor    edx,edx
   180755d13:	48 8b cf             	mov    rcx,rdi
   180755d16:	e8 b5 7d 15 02       	call   0x1828adad0
   180755d1b:	84 c0                	test   al,al
   180755d1d:	74 26                	je     0x180755d45
   180755d1f:	48 8d 05 02 6f 3d 02 	lea    rax,[rip+0x23d6f02]        # 0x182b2cc28
   180755d26:	48 c7 45 e0 56 3d 34 	mov    QWORD PTR [rbp-0x20],0xffffffffa7343d56
   180755d2d:	a7 
   180755d2e:	4c 8d 86 08 01 00 00 	lea    r8,[rsi+0x108]
   180755d35:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755d39:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755d3d:	48 8b cf             	mov    rcx,rdi
   180755d40:	e8 2b 2d af ff       	call   0x180248a70
   180755d45:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755d4c:	00 
   180755d4d:	74 0e                	je     0x180755d5d
   180755d4f:	33 d2                	xor    edx,edx
   180755d51:	48 8b cf             	mov    rcx,rdi
   180755d54:	e8 77 7d 15 02       	call   0x1828adad0
   180755d59:	84 c0                	test   al,al
   180755d5b:	74 2c                	je     0x180755d89
   180755d5d:	48 8d 05 dc 6e 3d 02 	lea    rax,[rip+0x23d6edc]        # 0x182b2cc40
   180755d64:	c7 45 e0 8f 9f 86 51 	mov    DWORD PTR [rbp-0x20],0x51869f8f
   180755d6b:	4c 8d 86 0c 01 00 00 	lea    r8,[rsi+0x10c]
   180755d72:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755d76:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755d7a:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755d81:	48 8b cf             	mov    rcx,rdi
   180755d84:	e8 17 2c af ff       	call   0x1802489a0
   180755d89:	48 81 c4 80 00 00 00 	add    rsp,0x80
   180755d90:	5f                   	pop    rdi
   180755d91:	5e                   	pop    rsi
   180755d92:	5d                   	pop    rbp
   180755d93:	c3                   	ret
