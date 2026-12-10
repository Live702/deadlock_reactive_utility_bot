
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080acb0 <.text+0x809cb0>:
   18080acb0:	48 8b c4             	mov    rax,rsp
   18080acb3:	55                   	push   rbp
   18080acb4:	48 8d 68 a1          	lea    rbp,[rax-0x5f]
   18080acb8:	48 81 ec c0 00 00 00 	sub    rsp,0xc0
   18080acbf:	80 3d ca 7c 45 03 00 	cmp    BYTE PTR [rip+0x3457cca],0x0        # 0x183c62990
   18080acc6:	0f 84 9a 0a 00 00    	je     0x18080b766

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080accc <.text+0x809ccc>:
   18080accc:	48 89 58 18          	mov    QWORD PTR [rax+0x18],rbx
   18080acd0:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080acd4:	4c 89 78 d8          	mov    QWORD PTR [rax-0x28],r15
   18080acd8:	4c 8d 05 a1 7c 45 03 	lea    r8,[rip+0x3457ca1]        # 0x183c62980
   18080acdf:	48 8b 05 2a 7e 42 03 	mov    rax,QWORD PTR [rip+0x3427e2a]        # 0x183c32b10
   18080ace6:	4c 8d 3d 63 96 34 02 	lea    r15,[rip+0x2349663]        # 0x182b54350
   18080aced:	48 89 45 1f          	mov    QWORD PTR [rbp+0x1f],rax
   18080acf1:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080acf5:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080acf9:	4c 89 7d 27          	mov    QWORD PTR [rbp+0x27],r15
   18080acfd:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080ad01:	48 8d 0d 28 f4 ee 02 	lea    rcx,[rip+0x2eef428]        # 0x1836fa130
   18080ad08:	48 8d 45 2f          	lea    rax,[rbp+0x2f]
   18080ad0c:	33 db                	xor    ebx,ebx
   18080ad0e:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080ad12:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080ad16:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080ad1a:	8b 05 c8 87 ef 02    	mov    eax,DWORD PTR [rip+0x2ef87c8]        # 0x1837034e8
   18080ad20:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080ad23:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080ad27:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080ad2b:	48 8d 45 6b          	lea    rax,[rbp+0x6b]
   18080ad2f:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080ad33:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080ad37:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080ad3b:	48 8b 05 ae 7b 45 03 	mov    rax,QWORD PTR [rip+0x3457bae]        # 0x183c628f0
   18080ad42:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080ad46:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080ad49:	e8 52 84 ee ff       	call   0x1806f31a0
   18080ad4e:	88 05 3c 7c 45 03    	mov    BYTE PTR [rip+0x3457c3c],al        # 0x183c62990
   18080ad54:	84 c0                	test   al,al
   18080ad56:	0f 84 fa 09 00 00    	je     0x18080b756
   18080ad5c:	48 8b 05 25 5e 45 03 	mov    rax,QWORD PTR [rip+0x3455e25]        # 0x183c60b88
   18080ad63:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080ad67:	48 89 45 1f          	mov    QWORD PTR [rbp+0x1f],rax
   18080ad6b:	4c 8d 05 0e 7c 45 03 	lea    r8,[rip+0x3457c0e]        # 0x183c62980
   18080ad72:	48 8d 05 db 95 34 02 	lea    rax,[rip+0x23495db]        # 0x182b54354
   18080ad79:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080ad7c:	48 89 45 27          	mov    QWORD PTR [rbp+0x27],rax
   18080ad80:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18080ad84:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080ad88:	0f 57 c0             	xorps  xmm0,xmm0
   18080ad8b:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080ad8f:	48 8d 0d 9a f3 ee 02 	lea    rcx,[rip+0x2eef39a]        # 0x1836fa130
   18080ad96:	48 8d 45 2f          	lea    rax,[rbp+0x2f]
   18080ad9a:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080ad9e:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080ada2:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080ada6:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080adaa:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080adae:	48 8b 05 4b 7b 45 03 	mov    rax,QWORD PTR [rip+0x3457b4b]        # 0x183c62900
   18080adb5:	48 89 45 67          	mov    QWORD PTR [rbp+0x67],rax
   18080adb9:	f3 0f 7f 45 c7       	movdqu XMMWORD PTR [rbp-0x39],xmm0
   18080adbe:	e8 dd 83 ee ff       	call   0x1806f31a0
   18080adc3:	88 05 c7 7b 45 03    	mov    BYTE PTR [rip+0x3457bc7],al        # 0x183c62990
   18080adc9:	84 c0                	test   al,al
   18080adcb:	0f 84 85 09 00 00    	je     0x18080b756
   18080add1:	48 8b 05 b0 5d 45 03 	mov    rax,QWORD PTR [rip+0x3455db0]        # 0x183c60b88
   18080add8:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080addc:	48 89 45 1f          	mov    QWORD PTR [rbp+0x1f],rax
   18080ade0:	4c 8d 05 99 7b 45 03 	lea    r8,[rip+0x3457b99]        # 0x183c62980
   18080ade7:	48 8d 05 6a 95 34 02 	lea    rax,[rip+0x234956a]        # 0x182b54358
   18080adee:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080adf1:	48 89 45 27          	mov    QWORD PTR [rbp+0x27],rax
   18080adf5:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18080adf9:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080adfd:	0f 57 c0             	xorps  xmm0,xmm0
   18080ae00:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080ae04:	48 8d 0d 25 f3 ee 02 	lea    rcx,[rip+0x2eef325]        # 0x1836fa130
   18080ae0b:	48 8d 45 2f          	lea    rax,[rbp+0x2f]
   18080ae0f:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080ae13:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080ae17:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080ae1b:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080ae1f:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080ae23:	48 8b 05 ce 7a 45 03 	mov    rax,QWORD PTR [rip+0x3457ace]        # 0x183c628f8
   18080ae2a:	48 89 45 67          	mov    QWORD PTR [rbp+0x67],rax
   18080ae2e:	f3 0f 7f 45 c7       	movdqu XMMWORD PTR [rbp-0x39],xmm0
   18080ae33:	e8 68 83 ee ff       	call   0x1806f31a0
   18080ae38:	88 05 52 7b 45 03    	mov    BYTE PTR [rip+0x3457b52],al        # 0x183c62990
   18080ae3e:	84 c0                	test   al,al
   18080ae40:	0f 84 10 09 00 00    	je     0x18080b756
   18080ae46:	48 8b 05 eb 5b 45 03 	mov    rax,QWORD PTR [rip+0x3455beb]        # 0x183c60a38
   18080ae4d:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080ae51:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080ae55:	4c 8d 05 24 7b 45 03 	lea    r8,[rip+0x3457b24]        # 0x183c62980
   18080ae5c:	48 8b 05 0d 7d 42 03 	mov    rax,QWORD PTR [rip+0x3427d0d]        # 0x183c32b70
   18080ae63:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18080ae67:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080ae6b:	48 8d 0d be f2 ee 02 	lea    rcx,[rip+0x2eef2be]        # 0x1836fa130
   18080ae72:	48 8d 45 ef          	lea    rax,[rbp-0x11]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080ae76 <.text+0x809e76>:
   18080ae76:	48 89 bc 24 b8 00 00 	mov    QWORD PTR [rsp+0xb8],rdi
   18080ae7d:	00 
   18080ae7e:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080ae82:	48 8d 3d d3 94 34 02 	lea    rdi,[rip+0x23494d3]        # 0x182b5435c
   18080ae89:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080ae8d:	4c 89 a4 24 b0 00 00 	mov    QWORD PTR [rsp+0xb0],r12
   18080ae94:	00 
   18080ae95:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080ae99:	4c 8d 25 b8 39 31 02 	lea    r12,[rip+0x23139b8]        # 0x182b1e858
   18080aea0:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080aea4:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080aea7:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080aeab:	8b 05 c3 fd 3b 03    	mov    eax,DWORD PTR [rip+0x33bfdc3]        # 0x183bcac74
   18080aeb1:	89 45 1f             	mov    DWORD PTR [rbp+0x1f],eax
   18080aeb4:	8b 05 d6 fd 3b 03    	mov    eax,DWORD PTR [rip+0x33bfdd6]        # 0x183bcac90
   18080aeba:	89 45 23             	mov    DWORD PTR [rbp+0x23],eax
   18080aebd:	8b 05 25 86 ef 02    	mov    eax,DWORD PTR [rip+0x2ef8625]        # 0x1837034e8
   18080aec3:	89 45 27             	mov    DWORD PTR [rbp+0x27],eax
   18080aec6:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080aeca:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080aece:	48 8d 45 2b          	lea    rax,[rbp+0x2b]
   18080aed2:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080aed6:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080aeda:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080aede:	48 8b 05 23 7a 45 03 	mov    rax,QWORD PTR [rip+0x3457a23]        # 0x183c62908
   18080aee5:	48 89 45 67          	mov    QWORD PTR [rbp+0x67],rax
   18080aee9:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080aeed:	4c 89 65 07          	mov    QWORD PTR [rbp+0x7],r12
   18080aef1:	e8 aa 82 ee ff       	call   0x1806f31a0
   18080aef6:	88 05 94 7a 45 03    	mov    BYTE PTR [rip+0x3457a94],al        # 0x183c62990
   18080aefc:	84 c0                	test   al,al
   18080aefe:	0f 84 42 08 00 00    	je     0x18080b746
   18080af04:	48 8b 05 ad 5c 45 03 	mov    rax,QWORD PTR [rip+0x3455cad]        # 0x183c60bb8
   18080af0b:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080af0f:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080af13:	4c 8d 05 66 7a 45 03 	lea    r8,[rip+0x3457a66]        # 0x183c62980
   18080af1a:	48 8d 05 3f 94 34 02 	lea    rax,[rip+0x234943f]        # 0x182b54360

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080af21 <.text+0x809f21>:
   18080af21:	4c 89 b4 24 a8 00 00 	mov    QWORD PTR [rsp+0xa8],r14
   18080af28:	00 
   18080af29:	48 89 45 f7          	mov    QWORD PTR [rbp-0x9],rax
   18080af2d:	4c 8d 35 f4 67 2f 02 	lea    r14,[rip+0x22f67f4]        # 0x182b01728
   18080af34:	48 8b 05 85 5c 45 03 	mov    rax,QWORD PTR [rip+0x3455c85]        # 0x183c60bc0
   18080af3b:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080af3f:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080af43:	48 8d 0d e6 f1 ee 02 	lea    rcx,[rip+0x2eef1e6]        # 0x1836fa130
   18080af4a:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080af4e:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080af51:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080af55:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080af59:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080af5d:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080af61:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080af65:	8b 05 7d 85 ef 02    	mov    eax,DWORD PTR [rip+0x2ef857d]        # 0x1837034e8
   18080af6b:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080af6e:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080af72:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080af76:	48 8d 45 6b          	lea    rax,[rbp+0x6b]
   18080af7a:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080af7e:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080af82:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080af86:	48 8b 05 83 79 45 03 	mov    rax,QWORD PTR [rip+0x3457983]        # 0x183c62910
   18080af8d:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080af91:	4c 89 75 07          	mov    QWORD PTR [rbp+0x7],r14
   18080af95:	e8 06 82 ee ff       	call   0x1806f31a0
   18080af9a:	88 05 f0 79 45 03    	mov    BYTE PTR [rip+0x34579f0],al        # 0x183c62990
   18080afa0:	84 c0                	test   al,al
   18080afa2:	0f 84 96 07 00 00    	je     0x18080b73e
   18080afa8:	48 8b 05 99 5a 45 03 	mov    rax,QWORD PTR [rip+0x3455a99]        # 0x183c60a48
   18080afaf:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080afb3:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080afb7:	4c 8d 05 c2 79 45 03 	lea    r8,[rip+0x34579c2]        # 0x183c62980
   18080afbe:	48 8b 05 ab 7b 42 03 	mov    rax,QWORD PTR [rip+0x3427bab]        # 0x183c32b70
   18080afc5:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080afc9:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080afcd:	48 8d 0d 5c f1 ee 02 	lea    rcx,[rip+0x2eef15c]        # 0x1836fa130
   18080afd4:	48 8d 45 ef          	lea    rax,[rbp-0x11]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080afd8 <.text+0x809fd8>:
   18080afd8:	48 89 b4 24 e8 00 00 	mov    QWORD PTR [rsp+0xe8],rsi
   18080afdf:	00 
   18080afe0:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080afe4:	48 8d 35 79 93 34 02 	lea    rsi,[rip+0x2349379]        # 0x182b54364
   18080afeb:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080afef:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080aff2:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080aff6:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080affa:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080affe:	8b 05 f8 84 ef 02    	mov    eax,DWORD PTR [rip+0x2ef84f8]        # 0x1837034fc
   18080b004:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b007:	8b 05 db 84 ef 02    	mov    eax,DWORD PTR [rip+0x2ef84db]        # 0x1837034e8
   18080b00d:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b010:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b014:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b018:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b01c:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b020:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b024:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b028:	48 8b 05 e9 78 45 03 	mov    rax,QWORD PTR [rip+0x34578e9]        # 0x183c62918
   18080b02f:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b033:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080b037:	48 89 75 07          	mov    QWORD PTR [rbp+0x7],rsi
   18080b03b:	e8 60 81 ee ff       	call   0x1806f31a0
   18080b040:	88 05 4a 79 45 03    	mov    BYTE PTR [rip+0x345794a],al        # 0x183c62990
   18080b046:	84 c0                	test   al,al
   18080b048:	0f 84 e8 06 00 00    	je     0x18080b736
   18080b04e:	48 8b 05 43 5b 45 03 	mov    rax,QWORD PTR [rip+0x3455b43]        # 0x183c60b98
   18080b055:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b059:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b05d:	4c 8d 05 1c 79 45 03 	lea    r8,[rip+0x345791c]        # 0x183c62980
   18080b064:	48 8b 05 dd 59 45 03 	mov    rax,QWORD PTR [rip+0x34559dd]        # 0x183c60a48
   18080b06b:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b06f:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b073:	48 8d 0d b6 f0 ee 02 	lea    rcx,[rip+0x2eef0b6]        # 0x1836fa130
   18080b07a:	48 8b 05 ef 7a 42 03 	mov    rax,QWORD PTR [rip+0x3427aef]        # 0x183c32b70
   18080b081:	48 89 45 0f          	mov    QWORD PTR [rbp+0xf],rax
   18080b085:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b089:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b08d:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b091:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b095:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b099:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b09d:	8b 05 59 84 ef 02    	mov    eax,DWORD PTR [rip+0x2ef8459]        # 0x1837034fc
   18080b0a3:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b0a6:	8b 05 3c 84 ef 02    	mov    eax,DWORD PTR [rip+0x2ef843c]        # 0x1837034e8
   18080b0ac:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b0af:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b0b3:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b0b7:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b0bb:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b0bf:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b0c3:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b0c7:	48 8b 05 7a 78 45 03 	mov    rax,QWORD PTR [rip+0x345787a]        # 0x183c62948
   18080b0ce:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b0d2:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b0d5:	4c 89 75 f7          	mov    QWORD PTR [rbp-0x9],r14
   18080b0d9:	48 89 7d 07          	mov    QWORD PTR [rbp+0x7],rdi
   18080b0dd:	48 89 75 17          	mov    QWORD PTR [rbp+0x17],rsi
   18080b0e1:	e8 ba 80 ee ff       	call   0x1806f31a0
   18080b0e6:	88 05 a4 78 45 03    	mov    BYTE PTR [rip+0x34578a4],al        # 0x183c62990
   18080b0ec:	84 c0                	test   al,al
   18080b0ee:	0f 84 42 06 00 00    	je     0x18080b736
   18080b0f4:	48 8b 05 85 5a 45 03 	mov    rax,QWORD PTR [rip+0x3455a85]        # 0x183c60b80
   18080b0fb:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b0ff:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b103:	4c 8d 05 76 78 45 03 	lea    r8,[rip+0x3457876]        # 0x183c62980
   18080b10a:	48 8b 05 8f 5a 45 03 	mov    rax,QWORD PTR [rip+0x3455a8f]        # 0x183c60ba0
   18080b111:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b115:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b119:	48 8d 0d 10 f0 ee 02 	lea    rcx,[rip+0x2eef010]        # 0x1836fa130
   18080b120:	48 8b 05 81 5a 45 03 	mov    rax,QWORD PTR [rip+0x3455a81]        # 0x183c60ba8
   18080b127:	48 89 45 0f          	mov    QWORD PTR [rbp+0xf],rax
   18080b12b:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b12f:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b133:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b137:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b13b:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b13f:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b143:	8b 05 eb ba f2 02    	mov    eax,DWORD PTR [rip+0x2f2baeb]        # 0x183736c34
   18080b149:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b14c:	8b 05 96 83 ef 02    	mov    eax,DWORD PTR [rip+0x2ef8396]        # 0x1837034e8
   18080b152:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b155:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b159:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b15d:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b161:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b165:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b169:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b16d:	48 8b 05 cc 77 45 03 	mov    rax,QWORD PTR [rip+0x34577cc]        # 0x183c62940
   18080b174:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b178:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b17b:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080b17f:	4c 89 7d 07          	mov    QWORD PTR [rbp+0x7],r15
   18080b183:	4c 89 75 17          	mov    QWORD PTR [rbp+0x17],r14
   18080b187:	e8 14 80 ee ff       	call   0x1806f31a0
   18080b18c:	88 05 fe 77 45 03    	mov    BYTE PTR [rip+0x34577fe],al        # 0x183c62990
   18080b192:	84 c0                	test   al,al
   18080b194:	0f 84 9c 05 00 00    	je     0x18080b736
   18080b19a:	48 8b 05 0f 5a 45 03 	mov    rax,QWORD PTR [rip+0x3455a0f]        # 0x183c60bb0
   18080b1a1:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b1a5:	48 89 45 1f          	mov    QWORD PTR [rbp+0x1f],rax
   18080b1a9:	4c 8d 05 d0 77 45 03 	lea    r8,[rip+0x34577d0]        # 0x183c62980
   18080b1b0:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b1b4:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b1b7:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b1bb:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b1bf:	48 8d 45 2f          	lea    rax,[rbp+0x2f]
   18080b1c3:	48 89 75 27          	mov    QWORD PTR [rbp+0x27],rsi
   18080b1c7:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b1cb:	48 8d 0d 5e ef ee 02 	lea    rcx,[rip+0x2eeef5e]        # 0x1836fa130
   18080b1d2:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b1d6:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b1da:	8b 05 54 ba f2 02    	mov    eax,DWORD PTR [rip+0x2f2ba54]        # 0x183736c34
   18080b1e0:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b1e3:	8b 05 ff 82 ef 02    	mov    eax,DWORD PTR [rip+0x2ef82ff]        # 0x1837034e8
   18080b1e9:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b1ec:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b1f0:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b1f4:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b1f8:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b1fc:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b200:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b204:	48 8b 05 2d 77 45 03 	mov    rax,QWORD PTR [rip+0x345772d]        # 0x183c62938
   18080b20b:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b20f:	e8 8c 7f ee ff       	call   0x1806f31a0
   18080b214:	88 05 76 77 45 03    	mov    BYTE PTR [rip+0x3457776],al        # 0x183c62990
   18080b21a:	84 c0                	test   al,al
   18080b21c:	0f 84 14 05 00 00    	je     0x18080b736
   18080b222:	48 8b 05 57 59 45 03 	mov    rax,QWORD PTR [rip+0x3455957]        # 0x183c60b80
   18080b229:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b22d:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b231:	4c 8d 05 48 77 45 03 	lea    r8,[rip+0x3457748]        # 0x183c62980
   18080b238:	48 8b 05 51 59 45 03 	mov    rax,QWORD PTR [rip+0x3455951]        # 0x183c60b90
   18080b23f:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b243:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b247:	48 8d 0d e2 ee ee 02 	lea    rcx,[rip+0x2eeeee2]        # 0x1836fa130
   18080b24e:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b252:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b255:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b259:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080b25d:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b261:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b265:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b269:	8b 05 7d 82 ef 02    	mov    eax,DWORD PTR [rip+0x2ef827d]        # 0x1837034ec
   18080b26f:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b272:	8b 05 70 82 ef 02    	mov    eax,DWORD PTR [rip+0x2ef8270]        # 0x1837034e8
   18080b278:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b27b:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b27f:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b283:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b287:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b28b:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b28f:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b293:	48 8b 05 86 76 45 03 	mov    rax,QWORD PTR [rip+0x3457686]        # 0x183c62920
   18080b29a:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b29e:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080b2a2:	4c 89 75 07          	mov    QWORD PTR [rbp+0x7],r14
   18080b2a6:	e8 f5 7e ee ff       	call   0x1806f31a0
   18080b2ab:	88 05 df 76 45 03    	mov    BYTE PTR [rip+0x34576df],al        # 0x183c62990
   18080b2b1:	84 c0                	test   al,al
   18080b2b3:	0f 84 7d 04 00 00    	je     0x18080b736
   18080b2b9:	48 8b 05 c0 58 45 03 	mov    rax,QWORD PTR [rip+0x34558c0]        # 0x183c60b80
   18080b2c0:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b2c4:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b2c8:	4c 8d 05 b1 76 45 03 	lea    r8,[rip+0x34576b1]        # 0x183c62980
   18080b2cf:	48 8b 05 ca 58 45 03 	mov    rax,QWORD PTR [rip+0x34558ca]        # 0x183c60ba0
   18080b2d6:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b2da:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b2de:	48 8d 0d 4b ee ee 02 	lea    rcx,[rip+0x2eeee4b]        # 0x1836fa130
   18080b2e5:	48 8b 05 bc 58 45 03 	mov    rax,QWORD PTR [rip+0x34558bc]        # 0x183c60ba8
   18080b2ec:	48 89 45 0f          	mov    QWORD PTR [rbp+0xf],rax
   18080b2f0:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b2f4:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b2f8:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b2fc:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b300:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b304:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b308:	8b 05 26 b9 f2 02    	mov    eax,DWORD PTR [rip+0x2f2b926]        # 0x183736c34
   18080b30e:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b311:	8b 05 d1 81 ef 02    	mov    eax,DWORD PTR [rip+0x2ef81d1]        # 0x1837034e8
   18080b317:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b31a:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b31e:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b322:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b326:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b32a:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b32e:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b332:	48 8b 05 ef 75 45 03 	mov    rax,QWORD PTR [rip+0x34575ef]        # 0x183c62928
   18080b339:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b33d:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b340:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080b344:	4c 89 7d 07          	mov    QWORD PTR [rbp+0x7],r15
   18080b348:	4c 89 75 17          	mov    QWORD PTR [rbp+0x17],r14
   18080b34c:	e8 4f 7e ee ff       	call   0x1806f31a0
   18080b351:	88 05 39 76 45 03    	mov    BYTE PTR [rip+0x3457639],al        # 0x183c62990
   18080b357:	84 c0                	test   al,al
   18080b359:	0f 84 d7 03 00 00    	je     0x18080b736
   18080b35f:	48 8b 05 1a 58 45 03 	mov    rax,QWORD PTR [rip+0x345581a]        # 0x183c60b80
   18080b366:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b36a:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b36e:	4c 8d 05 0b 76 45 03 	lea    r8,[rip+0x345760b]        # 0x183c62980
   18080b375:	48 8b 05 f4 77 42 03 	mov    rax,QWORD PTR [rip+0x34277f4]        # 0x183c32b70
   18080b37c:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b380:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b384:	48 8d 0d a5 ed ee 02 	lea    rcx,[rip+0x2eeeda5]        # 0x1836fa130
   18080b38b:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b38f:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b392:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b396:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080b39a:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b39e:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b3a2:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b3a6:	8b 05 3c 81 ef 02    	mov    eax,DWORD PTR [rip+0x2ef813c]        # 0x1837034e8
   18080b3ac:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b3af:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b3b3:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b3b7:	48 8d 45 6b          	lea    rax,[rbp+0x6b]
   18080b3bb:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b3bf:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b3c3:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b3c7:	48 8b 05 62 75 45 03 	mov    rax,QWORD PTR [rip+0x3457562]        # 0x183c62930
   18080b3ce:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b3d2:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080b3d6:	48 89 75 07          	mov    QWORD PTR [rbp+0x7],rsi
   18080b3da:	e8 c1 7d ee ff       	call   0x1806f31a0
   18080b3df:	88 05 ab 75 45 03    	mov    BYTE PTR [rip+0x34575ab],al        # 0x183c62990
   18080b3e5:	84 c0                	test   al,al
   18080b3e7:	0f 84 49 03 00 00    	je     0x18080b736
   18080b3ed:	48 8b 05 54 56 45 03 	mov    rax,QWORD PTR [rip+0x3455654]        # 0x183c60a48
   18080b3f4:	4c 8d 3d 6d 8f 34 02 	lea    r15,[rip+0x2348f6d]        # 0x182b54368
   18080b3fb:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b3ff:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b403:	48 8b 05 66 77 42 03 	mov    rax,QWORD PTR [rip+0x3427766]        # 0x183c32b70
   18080b40a:	4c 8d 05 6f 75 45 03 	lea    r8,[rip+0x345756f]        # 0x183c62980
   18080b411:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b415:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18080b419:	48 8b 05 a8 57 45 03 	mov    rax,QWORD PTR [rip+0x34557a8]        # 0x183c60bc8
   18080b420:	48 8d 0d 09 ed ee 02 	lea    rcx,[rip+0x2eeed09]        # 0x1836fa130
   18080b427:	48 89 45 0f          	mov    QWORD PTR [rbp+0xf],rax
   18080b42b:	48 8d 05 f2 62 2f 02 	lea    rax,[rip+0x22f62f2]        # 0x182b01724
   18080b432:	48 89 45 17          	mov    QWORD PTR [rbp+0x17],rax
   18080b436:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b43a:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b43e:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b442:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b446:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b44a:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b44e:	8b 05 a8 80 ef 02    	mov    eax,DWORD PTR [rip+0x2ef80a8]        # 0x1837034fc
   18080b454:	89 45 1f             	mov    DWORD PTR [rbp+0x1f],eax
   18080b457:	8b 05 a3 80 ef 02    	mov    eax,DWORD PTR [rip+0x2ef80a3]        # 0x183703500
   18080b45d:	89 45 23             	mov    DWORD PTR [rbp+0x23],eax
   18080b460:	8b 05 82 80 ef 02    	mov    eax,DWORD PTR [rip+0x2ef8082]        # 0x1837034e8
   18080b466:	89 45 27             	mov    DWORD PTR [rbp+0x27],eax
   18080b469:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b46d:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b471:	48 8d 45 2b          	lea    rax,[rbp+0x2b]
   18080b475:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b479:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b47d:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b481:	48 8b 05 d0 74 45 03 	mov    rax,QWORD PTR [rip+0x34574d0]        # 0x183c62958
   18080b488:	48 89 45 67          	mov    QWORD PTR [rbp+0x67],rax
   18080b48c:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b48f:	4c 89 7d f7          	mov    QWORD PTR [rbp-0x9],r15
   18080b493:	48 89 75 07          	mov    QWORD PTR [rbp+0x7],rsi
   18080b497:	e8 04 7d ee ff       	call   0x1806f31a0
   18080b49c:	88 05 ee 74 45 03    	mov    BYTE PTR [rip+0x34574ee],al        # 0x183c62990
   18080b4a2:	84 c0                	test   al,al
   18080b4a4:	0f 84 8c 02 00 00    	je     0x18080b736
   18080b4aa:	48 8b 05 97 55 45 03 	mov    rax,QWORD PTR [rip+0x3455597]        # 0x183c60a48
   18080b4b1:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b4b5:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b4b9:	4c 8d 05 c0 74 45 03 	lea    r8,[rip+0x34574c0]        # 0x183c62980
   18080b4c0:	48 8b 05 a9 76 42 03 	mov    rax,QWORD PTR [rip+0x34276a9]        # 0x183c32b70
   18080b4c7:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b4cb:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b4cf:	48 8d 0d 5a ec ee 02 	lea    rcx,[rip+0x2eeec5a]        # 0x1836fa130
   18080b4d6:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b4da:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b4dd:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b4e1:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080b4e5:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b4e9:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b4ed:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b4f1:	8b 05 f9 7f ef 02    	mov    eax,DWORD PTR [rip+0x2ef7ff9]        # 0x1837034f0
   18080b4f7:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b4fa:	8b 05 e8 7f ef 02    	mov    eax,DWORD PTR [rip+0x2ef7fe8]        # 0x1837034e8
   18080b500:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b503:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b507:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b50b:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b50f:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b513:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b517:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b51b:	48 8b 05 3e 74 45 03 	mov    rax,QWORD PTR [rip+0x345743e]        # 0x183c62960
   18080b522:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b526:	4c 89 7d f7          	mov    QWORD PTR [rbp-0x9],r15
   18080b52a:	48 89 75 07          	mov    QWORD PTR [rbp+0x7],rsi
   18080b52e:	e8 6d 7c ee ff       	call   0x1806f31a0
   18080b533:	88 05 57 74 45 03    	mov    BYTE PTR [rip+0x3457457],al        # 0x183c62990
   18080b539:	84 c0                	test   al,al
   18080b53b:	0f 84 f5 01 00 00    	je     0x18080b736
   18080b541:	48 8b 05 00 55 45 03 	mov    rax,QWORD PTR [rip+0x3455500]        # 0x183c60a48
   18080b548:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b54c:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b550:	4c 8d 05 29 74 45 03 	lea    r8,[rip+0x3457429]        # 0x183c62980
   18080b557:	48 8b 05 12 76 42 03 	mov    rax,QWORD PTR [rip+0x3427612]        # 0x183c32b70
   18080b55e:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b562:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b566:	48 8d 0d c3 eb ee 02 	lea    rcx,[rip+0x2eeebc3]        # 0x1836fa130
   18080b56d:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b571:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b574:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b578:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080b57c:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b580:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b584:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b588:	8b 05 5a 7f ef 02    	mov    eax,DWORD PTR [rip+0x2ef7f5a]        # 0x1837034e8
   18080b58e:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b591:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b595:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b599:	48 8d 45 6b          	lea    rax,[rbp+0x6b]
   18080b59d:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b5a1:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b5a5:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b5a9:	48 8b 05 b8 73 45 03 	mov    rax,QWORD PTR [rip+0x34573b8]        # 0x183c62968
   18080b5b0:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b5b4:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18080b5b8:	48 89 75 07          	mov    QWORD PTR [rbp+0x7],rsi
   18080b5bc:	e8 df 7b ee ff       	call   0x1806f31a0
   18080b5c1:	88 05 c9 73 45 03    	mov    BYTE PTR [rip+0x34573c9],al        # 0x183c62990
   18080b5c7:	84 c0                	test   al,al
   18080b5c9:	0f 84 67 01 00 00    	je     0x18080b736
   18080b5cf:	48 8b 05 fa 55 45 03 	mov    rax,QWORD PTR [rip+0x34555fa]        # 0x183c60bd0
   18080b5d6:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b5da:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b5de:	4c 8d 05 9b 73 45 03 	lea    r8,[rip+0x345739b]        # 0x183c62980
   18080b5e5:	48 8d 05 80 8d 34 02 	lea    rax,[rip+0x2348d80]        # 0x182b5436c
   18080b5ec:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b5ef:	48 89 45 f7          	mov    QWORD PTR [rbp-0x9],rax
   18080b5f3:	48 8d 55 67          	lea    rdx,[rbp+0x67]
   18080b5f7:	48 8b 05 72 75 42 03 	mov    rax,QWORD PTR [rip+0x3427572]        # 0x183c32b70
   18080b5fe:	48 8d 0d 2b eb ee 02 	lea    rcx,[rip+0x2eeeb2b]        # 0x1836fa130
   18080b605:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b609:	48 8d 05 60 8d 34 02 	lea    rax,[rip+0x2348d60]        # 0x182b54370
   18080b610:	48 89 45 07          	mov    QWORD PTR [rbp+0x7],rax
   18080b614:	48 8b 05 c5 55 45 03 	mov    rax,QWORD PTR [rip+0x34555c5]        # 0x183c60be0
   18080b61b:	48 89 45 0f          	mov    QWORD PTR [rbp+0xf],rax
   18080b61f:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b623:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b627:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b62b:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b62f:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b633:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b637:	8b 05 37 f6 3b 03    	mov    eax,DWORD PTR [rip+0x33bf637]        # 0x183bcac74
   18080b63d:	89 45 1f             	mov    DWORD PTR [rbp+0x1f],eax
   18080b640:	8b 05 4a f6 3b 03    	mov    eax,DWORD PTR [rip+0x33bf64a]        # 0x183bcac90
   18080b646:	89 45 23             	mov    DWORD PTR [rbp+0x23],eax
   18080b649:	8b 05 a5 7e ef 02    	mov    eax,DWORD PTR [rip+0x2ef7ea5]        # 0x1837034f4
   18080b64f:	89 45 27             	mov    DWORD PTR [rbp+0x27],eax
   18080b652:	8b 05 dc b5 f2 02    	mov    eax,DWORD PTR [rip+0x2f2b5dc]        # 0x183736c34
   18080b658:	89 45 2b             	mov    DWORD PTR [rbp+0x2b],eax
   18080b65b:	8b 05 eb b5 f2 02    	mov    eax,DWORD PTR [rip+0x2f2b5eb]        # 0x183736c4c
   18080b661:	89 45 2f             	mov    DWORD PTR [rbp+0x2f],eax
   18080b664:	8b 05 7e 7e ef 02    	mov    eax,DWORD PTR [rip+0x2ef7e7e]        # 0x1837034e8
   18080b66a:	89 45 33             	mov    DWORD PTR [rbp+0x33],eax
   18080b66d:	48 8d 45 1f          	lea    rax,[rbp+0x1f]
   18080b671:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b675:	48 8d 45 37          	lea    rax,[rbp+0x37]
   18080b679:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b67d:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b681:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b685:	48 8b 05 e4 72 45 03 	mov    rax,QWORD PTR [rip+0x34572e4]        # 0x183c62970
   18080b68c:	48 89 45 67          	mov    QWORD PTR [rbp+0x67],rax
   18080b690:	4c 89 75 17          	mov    QWORD PTR [rbp+0x17],r14
   18080b694:	e8 07 7b ee ff       	call   0x1806f31a0
   18080b699:	88 05 f1 72 45 03    	mov    BYTE PTR [rip+0x34572f1],al        # 0x183c62990
   18080b69f:	84 c0                	test   al,al
   18080b6a1:	0f 84 8f 00 00 00    	je     0x18080b736
   18080b6a7:	48 8b 05 62 74 42 03 	mov    rax,QWORD PTR [rip+0x3427462]        # 0x183c32b10
   18080b6ae:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   18080b6b2:	48 89 45 ef          	mov    QWORD PTR [rbp-0x11],rax
   18080b6b6:	4c 8d 05 c3 72 45 03 	lea    r8,[rip+0x34572c3]        # 0x183c62980
   18080b6bd:	48 8b 05 1c 55 45 03 	mov    rax,QWORD PTR [rip+0x345551c]        # 0x183c60be0
   18080b6c4:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   18080b6c8:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18080b6cc:	48 8d 0d 5d ea ee 02 	lea    rcx,[rip+0x2eeea5d]        # 0x1836fa130
   18080b6d3:	48 8d 45 ef          	lea    rax,[rbp-0x11]
   18080b6d7:	89 5d d7             	mov    DWORD PTR [rbp-0x29],ebx
   18080b6da:	48 89 45 b7          	mov    QWORD PTR [rbp-0x49],rax
   18080b6de:	48 8d 45 0f          	lea    rax,[rbp+0xf]
   18080b6e2:	48 89 45 bf          	mov    QWORD PTR [rbp-0x41],rax
   18080b6e6:	48 8d 45 b7          	lea    rax,[rbp-0x49]
   18080b6ea:	48 89 45 df          	mov    QWORD PTR [rbp-0x21],rax
   18080b6ee:	8b 05 08 7e ef 02    	mov    eax,DWORD PTR [rip+0x2ef7e08]        # 0x1837034fc
   18080b6f4:	89 45 67             	mov    DWORD PTR [rbp+0x67],eax
   18080b6f7:	8b 05 eb 7d ef 02    	mov    eax,DWORD PTR [rip+0x2ef7deb]        # 0x1837034e8
   18080b6fd:	89 45 6b             	mov    DWORD PTR [rbp+0x6b],eax
   18080b700:	48 8d 45 67          	lea    rax,[rbp+0x67]
   18080b704:	48 89 45 c7          	mov    QWORD PTR [rbp-0x39],rax
   18080b708:	48 8d 45 6f          	lea    rax,[rbp+0x6f]
   18080b70c:	48 89 45 cf          	mov    QWORD PTR [rbp-0x31],rax
   18080b710:	48 8d 45 c7          	lea    rax,[rbp-0x39]
   18080b714:	48 89 45 e7          	mov    QWORD PTR [rbp-0x19],rax
   18080b718:	48 8b 05 59 72 45 03 	mov    rax,QWORD PTR [rip+0x3457259]        # 0x183c62978
   18080b71f:	48 89 45 6f          	mov    QWORD PTR [rbp+0x6f],rax
   18080b723:	4c 89 65 f7          	mov    QWORD PTR [rbp-0x9],r12
   18080b727:	4c 89 75 07          	mov    QWORD PTR [rbp+0x7],r14
   18080b72b:	e8 70 7a ee ff       	call   0x1806f31a0
   18080b730:	88 05 5a 72 45 03    	mov    BYTE PTR [rip+0x345725a],al        # 0x183c62990
   18080b736:	48 8b b4 24 e8 00 00 	mov    rsi,QWORD PTR [rsp+0xe8]
   18080b73d:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080b73e <.text+0x80a73e>:
   18080b73e:	4c 8b b4 24 a8 00 00 	mov    r14,QWORD PTR [rsp+0xa8]
   18080b745:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080b746 <.text+0x80a746>:
   18080b746:	48 8b bc 24 b8 00 00 	mov    rdi,QWORD PTR [rsp+0xb8]
   18080b74d:	00 
   18080b74e:	4c 8b a4 24 b0 00 00 	mov    r12,QWORD PTR [rsp+0xb0]
   18080b755:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080b756 <.text+0x80a756>:
   18080b756:	48 8b 9c 24 e0 00 00 	mov    rbx,QWORD PTR [rsp+0xe0]
   18080b75d:	00 
   18080b75e:	4c 8b bc 24 a0 00 00 	mov    r15,QWORD PTR [rsp+0xa0]
   18080b765:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018080b766 <.text+0x80a766>:
   18080b766:	48 81 c4 c0 00 00 00 	add    rsp,0xc0
   18080b76d:	5d                   	pop    rbp
   18080b76e:	c3                   	ret
