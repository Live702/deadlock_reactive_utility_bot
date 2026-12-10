
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018067dbc0 <.text+0x67cbc0>:
   18067dbc0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   18067dbc5:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   18067dbca:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   18067dbcf:	55                   	push   rbp
   18067dbd0:	48 8b ec             	mov    rbp,rsp
   18067dbd3:	48 83 ec 40          	sub    rsp,0x40
   18067dbd7:	48 8b 02             	mov    rax,QWORD PTR [rdx]
   18067dbda:	48 8b f9             	mov    rdi,rcx
   18067dbdd:	33 f6                	xor    esi,esi
   18067dbdf:	48 c7 45 e8 1e 00 00 	mov    QWORD PTR [rbp-0x18],0x1e
   18067dbe6:	00 
   18067dbe7:	48 8d 15 52 eb 4b 02 	lea    rdx,[rip+0x24beb52]        # 0x182b3c740
   18067dbee:	49 8b d8             	mov    rbx,r8
   18067dbf1:	48 89 55 e0          	mov    QWORD PTR [rbp-0x20],rdx
   18067dbf5:	48 8d 0d 1c eb 4b 02 	lea    rcx,[rip+0x24beb1c]        # 0x182b3c718
   18067dbfc:	48 89 0f             	mov    QWORD PTR [rdi],rcx
   18067dbff:	48 8d 0d 82 c5 4b 02 	lea    rcx,[rip+0x24bc582]        # 0x182b3a188
   18067dc06:	48 89 47 08          	mov    QWORD PTR [rdi+0x8],rax
   18067dc0a:	89 77 10             	mov    DWORD PTR [rdi+0x10],esi
   18067dc0d:	40 88 77 14          	mov    BYTE PTR [rdi+0x14],sil
   18067dc11:	40 88 77 30          	mov    BYTE PTR [rdi+0x30],sil
   18067dc15:	0f 10 45 e0          	movups xmm0,XMMWORD PTR [rbp-0x20]
   18067dc19:	48 89 4d f0          	mov    QWORD PTR [rbp-0x10],rcx
   18067dc1d:	f2 0f 10 4d f0       	movsd  xmm1,QWORD PTR [rbp-0x10]
   18067dc22:	0f 11 47 18          	movups XMMWORD PTR [rdi+0x18],xmm0
   18067dc26:	48 89 4d f0          	mov    QWORD PTR [rbp-0x10],rcx
   18067dc2a:	48 8d 8f 1c 01 00 00 	lea    rcx,[rdi+0x11c]
   18067dc31:	f2 0f 11 4f 28       	movsd  QWORD PTR [rdi+0x28],xmm1
   18067dc36:	f2 0f 10 05 ba f1 36 	movsd  xmm0,QWORD PTR [rip+0x236f1ba]        # 0x1829ecdf8
   18067dc3d:	02 
   18067dc3e:	f2 0f 11 47 34       	movsd  QWORD PTR [rdi+0x34],xmm0
   18067dc43:	8b 05 b7 f1 36 02    	mov    eax,DWORD PTR [rip+0x236f1b7]        # 0x1829ece00
   18067dc49:	89 47 3c             	mov    DWORD PTR [rdi+0x3c],eax
   18067dc4c:	f2 0f 10 05 04 f2 36 	movsd  xmm0,QWORD PTR [rip+0x236f204]        # 0x1829ece58
   18067dc53:	02 
   18067dc54:	f2 0f 11 47 40       	movsd  QWORD PTR [rdi+0x40],xmm0
   18067dc59:	8b 05 01 f2 36 02    	mov    eax,DWORD PTR [rip+0x236f201]        # 0x1829ece60
   18067dc5f:	89 47 48             	mov    DWORD PTR [rdi+0x48],eax
   18067dc62:	f2 0f 10 4d f0       	movsd  xmm1,QWORD PTR [rbp-0x10]
   18067dc67:	c7 47 4c ff ff ff ff 	mov    DWORD PTR [rdi+0x4c],0xffffffff
   18067dc6e:	89 77 50             	mov    DWORD PTR [rdi+0x50],esi
   18067dc71:	48 c7 47 54 ff ff ff 	mov    QWORD PTR [rdi+0x54],0xffffffffffffffff
   18067dc78:	ff 
   18067dc79:	89 77 60             	mov    DWORD PTR [rdi+0x60],esi
   18067dc7c:	c7 47 64 ff ff 7f 7f 	mov    DWORD PTR [rdi+0x64],0x7f7fffff
   18067dc83:	40 88 b7 80 00 00 00 	mov    BYTE PTR [rdi+0x80],sil
   18067dc8a:	48 89 55 e0          	mov    QWORD PTR [rbp-0x20],rdx
   18067dc8e:	48 c7 45 e8 1e 00 00 	mov    QWORD PTR [rbp-0x18],0x1e
   18067dc95:	00 
   18067dc96:	0f 10 45 e0          	movups xmm0,XMMWORD PTR [rbp-0x20]
   18067dc9a:	0f 11 47 68          	movups XMMWORD PTR [rdi+0x68],xmm0
   18067dc9e:	f2 0f 11 4f 78       	movsd  QWORD PTR [rdi+0x78],xmm1
   18067dca3:	f2 0f 10 05 4d f1 36 	movsd  xmm0,QWORD PTR [rip+0x236f14d]        # 0x1829ecdf8
   18067dcaa:	02 
   18067dcab:	f2 0f 11 87 84 00 00 	movsd  QWORD PTR [rdi+0x84],xmm0
   18067dcb2:	00 
   18067dcb3:	8b 05 47 f1 36 02    	mov    eax,DWORD PTR [rip+0x236f147]        # 0x1829ece00
   18067dcb9:	89 87 8c 00 00 00    	mov    DWORD PTR [rdi+0x8c],eax
   18067dcbf:	f2 0f 10 05 91 f1 36 	movsd  xmm0,QWORD PTR [rip+0x236f191]        # 0x1829ece58
   18067dcc6:	02 
   18067dcc7:	f2 0f 11 87 90 00 00 	movsd  QWORD PTR [rdi+0x90],xmm0
   18067dcce:	00 
   18067dccf:	8b 05 8b f1 36 02    	mov    eax,DWORD PTR [rip+0x236f18b]        # 0x1829ece60
   18067dcd5:	89 87 98 00 00 00    	mov    DWORD PTR [rdi+0x98],eax
   18067dcdb:	c7 87 9c 00 00 00 ff 	mov    DWORD PTR [rdi+0x9c],0xffffffff
   18067dce2:	ff ff ff 
   18067dce5:	89 b7 a0 00 00 00    	mov    DWORD PTR [rdi+0xa0],esi
   18067dceb:	48 c7 87 a4 00 00 00 	mov    QWORD PTR [rdi+0xa4],0xffffffffffffffff
   18067dcf2:	ff ff ff ff 
   18067dcf6:	89 b7 b0 00 00 00    	mov    DWORD PTR [rdi+0xb0],esi
   18067dcfc:	48 c7 87 b4 00 00 00 	mov    QWORD PTR [rdi+0xb4],0x7f7fffff
   18067dd03:	ff ff 7f 7f 
   18067dd07:	48 89 b7 c0 00 00 00 	mov    QWORD PTR [rdi+0xc0],rsi
   18067dd0e:	48 89 b7 c8 00 00 00 	mov    QWORD PTR [rdi+0xc8],rsi
   18067dd15:	48 89 b7 d8 00 00 00 	mov    QWORD PTR [rdi+0xd8],rsi
   18067dd1c:	48 89 b7 e0 00 00 00 	mov    QWORD PTR [rdi+0xe0],rsi
   18067dd23:	89 b7 d0 00 00 00    	mov    DWORD PTR [rdi+0xd0],esi
   18067dd29:	48 89 b7 f0 00 00 00 	mov    QWORD PTR [rdi+0xf0],rsi
   18067dd30:	48 89 b7 f8 00 00 00 	mov    QWORD PTR [rdi+0xf8],rsi
   18067dd37:	89 b7 e8 00 00 00    	mov    DWORD PTR [rdi+0xe8],esi
   18067dd3d:	66 89 b7 00 01 00 00 	mov    WORD PTR [rdi+0x100],si
   18067dd44:	40 88 b7 02 01 00 00 	mov    BYTE PTR [rdi+0x102],sil
   18067dd4b:	48 89 b7 08 01 00 00 	mov    QWORD PTR [rdi+0x108],rsi
   18067dd52:	c7 87 10 01 00 00 ff 	mov    DWORD PTR [rdi+0x110],0xffffffff
   18067dd59:	ff ff ff 
   18067dd5c:	89 b7 14 01 00 00    	mov    DWORD PTR [rdi+0x114],esi
   18067dd62:	66 c7 87 18 01 00 00 	mov    WORD PTR [rdi+0x118],0xff00
   18067dd69:	00 ff 
   18067dd6b:	e8 10 73 fa ff       	call   0x180625080
   18067dd70:	0f 10 03             	movups xmm0,XMMWORD PTR [rbx]
   18067dd73:	89 b7 50 01 00 00    	mov    DWORD PTR [rdi+0x150],esi
   18067dd79:	48 8d 05 68 b5 4a 02 	lea    rax,[rip+0x24ab568]        # 0x182b292e8
   18067dd80:	48 89 b7 58 01 00 00 	mov    QWORD PTR [rdi+0x158],rsi
   18067dd87:	48 89 07             	mov    QWORD PTR [rdi],rax
   18067dd8a:	48 89 b7 60 01 00 00 	mov    QWORD PTR [rdi+0x160],rsi
   18067dd91:	c7 87 68 01 00 00 00 	mov    DWORD PTR [rdi+0x168],0xbf800000
   18067dd98:	00 80 bf 
   18067dd9b:	89 b7 70 01 00 00    	mov    DWORD PTR [rdi+0x170],esi
   18067dda1:	c7 87 74 01 00 00 00 	mov    DWORD PTR [rdi+0x174],0xbf800000
   18067dda8:	00 80 bf 
   18067ddab:	89 b7 78 01 00 00    	mov    DWORD PTR [rdi+0x178],esi
   18067ddb1:	c7 87 7c 01 00 00 00 	mov    DWORD PTR [rdi+0x17c],0xbf800000
   18067ddb8:	00 80 bf 
   18067ddbb:	c7 87 80 01 00 00 00 	mov    DWORD PTR [rdi+0x180],0xbf800000
   18067ddc2:	00 80 bf 
   18067ddc5:	0f 11 87 88 01 00 00 	movups XMMWORD PTR [rdi+0x188],xmm0
   18067ddcc:	48 8d 05 9d b5 4a 02 	lea    rax,[rip+0x24ab59d]        # 0x182b29370
   18067ddd3:	48 c7 45 e8 cb 00 00 	mov    QWORD PTR [rbp-0x18],0xcb
   18067ddda:	00 
   18067dddb:	f2 0f 10 4b 10       	movsd  xmm1,QWORD PTR [rbx+0x10]
   18067dde0:	f2 0f 11 8f 98 01 00 	movsd  QWORD PTR [rdi+0x198],xmm1
   18067dde7:	00 
   18067dde8:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   18067dded:	40 88 b7 b8 01 00 00 	mov    BYTE PTR [rdi+0x1b8],sil
   18067ddf4:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
   18067ddf8:	48 8d 05 11 b5 4a 02 	lea    rax,[rip+0x24ab511]        # 0x182b29310
   18067ddff:	0f 10 45 e0          	movups xmm0,XMMWORD PTR [rbp-0x20]
   18067de03:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
   18067de07:	f2 0f 10 4d f0       	movsd  xmm1,QWORD PTR [rbp-0x10]
   18067de0c:	0f 11 87 a0 01 00 00 	movups XMMWORD PTR [rdi+0x1a0],xmm0
   18067de13:	48 c7 45 e8 52 01 00 	mov    QWORD PTR [rbp-0x18],0x152
   18067de1a:	00 
   18067de1b:	f2 0f 11 8f b0 01 00 	movsd  QWORD PTR [rdi+0x1b0],xmm1
   18067de22:	00 
   18067de23:	f2 0f 10 05 cd ef 36 	movsd  xmm0,QWORD PTR [rip+0x236efcd]        # 0x1829ecdf8
   18067de2a:	02 
   18067de2b:	f2 0f 11 87 bc 01 00 	movsd  QWORD PTR [rdi+0x1bc],xmm0
   18067de32:	00 
   18067de33:	8b 05 c7 ef 36 02    	mov    eax,DWORD PTR [rip+0x236efc7]        # 0x1829ece00
   18067de39:	89 87 c4 01 00 00    	mov    DWORD PTR [rdi+0x1c4],eax
   18067de3f:	f2 0f 10 05 11 f0 36 	movsd  xmm0,QWORD PTR [rip+0x236f011]        # 0x1829ece58
   18067de46:	02 
   18067de47:	f2 0f 11 87 c8 01 00 	movsd  QWORD PTR [rdi+0x1c8],xmm0
   18067de4e:	00 
   18067de4f:	8b 05 0b f0 36 02    	mov    eax,DWORD PTR [rip+0x236f00b]        # 0x1829ece60
   18067de55:	89 87 d0 01 00 00    	mov    DWORD PTR [rdi+0x1d0],eax
   18067de5b:	48 8d 05 be b4 4a 02 	lea    rax,[rip+0x24ab4be]        # 0x182b29320
   18067de62:	89 b7 d8 01 00 00    	mov    DWORD PTR [rdi+0x1d8],esi
   18067de68:	c7 87 d4 01 00 00 ff 	mov    DWORD PTR [rdi+0x1d4],0xffffffff
   18067de6f:	ff ff ff 
   18067de72:	48 c7 87 dc 01 00 00 	mov    QWORD PTR [rdi+0x1dc],0xffffffffffffffff
   18067de79:	ff ff ff ff 
   18067de7d:	c7 87 e8 01 00 00 ff 	mov    DWORD PTR [rdi+0x1e8],0xffffffff
   18067de84:	ff ff ff 
   18067de87:	c7 87 ec 01 00 00 00 	mov    DWORD PTR [rdi+0x1ec],0xbf800000
   18067de8e:	00 80 bf 
   18067de91:	c7 87 f0 01 00 00 00 	mov    DWORD PTR [rdi+0x1f0],0xbf800000
   18067de98:	00 80 bf 
   18067de9b:	40 88 b7 10 02 00 00 	mov    BYTE PTR [rdi+0x210],sil
   18067dea2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
   18067dea6:	48 8d 05 c3 94 4a 02 	lea    rax,[rip+0x24a94c3]        # 0x182b27370
   18067dead:	0f 10 45 e0          	movups xmm0,XMMWORD PTR [rbp-0x20]
   18067deb1:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
   18067deb5:	f2 0f 10 4d f0       	movsd  xmm1,QWORD PTR [rbp-0x10]
   18067deba:	0f 11 87 f8 01 00 00 	movups XMMWORD PTR [rdi+0x1f8],xmm0
   18067dec1:	f2 0f 11 8f 08 02 00 	movsd  QWORD PTR [rdi+0x208],xmm1
   18067dec8:	00 
   18067dec9:	f2 0f 10 05 27 ef 36 	movsd  xmm0,QWORD PTR [rip+0x236ef27]        # 0x1829ecdf8
   18067ded0:	02 
   18067ded1:	f2 0f 11 87 14 02 00 	movsd  QWORD PTR [rdi+0x214],xmm0
   18067ded8:	00 
   18067ded9:	8b 05 21 ef 36 02    	mov    eax,DWORD PTR [rip+0x236ef21]        # 0x1829ece00
   18067dedf:	89 87 1c 02 00 00    	mov    DWORD PTR [rdi+0x21c],eax
   18067dee5:	f2 0f 10 05 6b ef 36 	movsd  xmm0,QWORD PTR [rip+0x236ef6b]        # 0x1829ece58
   18067deec:	02 
   18067deed:	f2 0f 11 87 20 02 00 	movsd  QWORD PTR [rdi+0x220],xmm0
   18067def4:	00 
   18067def5:	8b 05 65 ef 36 02    	mov    eax,DWORD PTR [rip+0x236ef65]        # 0x1829ece60
   18067defb:	89 87 28 02 00 00    	mov    DWORD PTR [rdi+0x228],eax
   18067df01:	89 b7 30 02 00 00    	mov    DWORD PTR [rdi+0x230],esi
   18067df07:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   18067df0c:	c7 87 2c 02 00 00 ff 	mov    DWORD PTR [rdi+0x22c],0xffffffff
   18067df13:	ff ff ff 
   18067df16:	48 c7 87 34 02 00 00 	mov    QWORD PTR [rdi+0x234],0xffffffffffffffff
   18067df1d:	ff ff ff ff 
   18067df21:	f2 0f 10 05 df ee 36 	movsd  xmm0,QWORD PTR [rip+0x236eedf]        # 0x1829ece08
   18067df28:	02 
   18067df29:	f2 0f 11 87 40 02 00 	movsd  QWORD PTR [rdi+0x240],xmm0
   18067df30:	00 
   18067df31:	8b 05 d9 ee 36 02    	mov    eax,DWORD PTR [rip+0x236eed9]        # 0x1829ece10
   18067df37:	89 87 48 02 00 00    	mov    DWORD PTR [rdi+0x248],eax
   18067df3d:	48 8b c7             	mov    rax,rdi
   18067df40:	c7 87 4c 02 00 00 00 	mov    DWORD PTR [rdi+0x24c],0xbf800000
   18067df47:	00 80 bf 
   18067df4a:	c6 87 50 02 00 00 01 	mov    BYTE PTR [rdi+0x250],0x1
   18067df51:	48 8b 7c 24 60       	mov    rdi,QWORD PTR [rsp+0x60]
   18067df56:	48 83 c4 40          	add    rsp,0x40
   18067df5a:	5d                   	pop    rbp
   18067df5b:	c3                   	ret
