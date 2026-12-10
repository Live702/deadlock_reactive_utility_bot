
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018060bfe0 <.text+0x60afe0>:
   18060bfe0:	40 53                	rex push rbx
   18060bfe2:	48 83 ec 60          	sub    rsp,0x60
   18060bfe6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18060bfe9:	48 8b d9             	mov    rbx,rcx
   18060bfec:	ff 90 c8 0a 00 00    	call   QWORD PTR [rax+0xac8]
   18060bff2:	84 c0                	test   al,al
   18060bff4:	0f 84 b4 00 00 00    	je     0x18060c0ae
   18060bffa:	80 bb 50 0d 00 00 00 	cmp    BYTE PTR [rbx+0xd50],0x0
   18060c001:	0f 84 a7 00 00 00    	je     0x18060c0ae
   18060c007:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   18060c00a:	48 8b cb             	mov    rcx,rbx
   18060c00d:	ff 90 00 0e 00 00    	call   QWORD PTR [rax+0xe00]
   18060c013:	84 c0                	test   al,al
   18060c015:	74 69                	je     0x18060c080
   18060c017:	80 3d 03 2c 0e 03 00 	cmp    BYTE PTR [rip+0x30e2c03],0x0        # 0x1836eec21
   18060c01e:	74 60                	je     0x18060c080
   18060c020:	48 8b 05 81 10 60 03 	mov    rax,QWORD PTR [rip+0x3601081]        # 0x183c0d0a8
   18060c027:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   18060c02b:	74 53                	je     0x18060c080
   18060c02d:	48 8d 05 dc a9 4f 02 	lea    rax,[rip+0x24fa9dc]        # 0x182b06a10
   18060c034:	48 89 5c 24 28       	mov    QWORD PTR [rsp+0x28],rbx
   18060c039:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   18060c03e:	4c 8d 44 24 20       	lea    r8,[rsp+0x20]
   18060c043:	48 8d 44 24 20       	lea    rax,[rsp+0x20]
   18060c048:	41 b1 01             	mov    r9b,0x1
   18060c04b:	48 8b d3             	mov    rdx,rbx
   18060c04e:	48 89 44 24 58       	mov    QWORD PTR [rsp+0x58],rax
   18060c053:	48 8d 0d b6 2b 0e 03 	lea    rcx,[rip+0x30e2bb6]        # 0x1836eec10
   18060c05a:	e8 41 e1 fd ff       	call   0x1805ea1a0
   18060c05f:	48 8b 4c 24 58       	mov    rcx,QWORD PTR [rsp+0x58]
   18060c064:	48 85 c9             	test   rcx,rcx
   18060c067:	74 45                	je     0x18060c0ae
   18060c069:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18060c06c:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   18060c071:	48 3b ca             	cmp    rcx,rdx
   18060c074:	0f 95 c2             	setne  dl
   18060c077:	ff 50 20             	call   QWORD PTR [rax+0x20]
   18060c07a:	48 83 c4 60          	add    rsp,0x60
   18060c07e:	5b                   	pop    rbx
   18060c07f:	c3                   	ret
   18060c080:	48 8b cb             	mov    rcx,rbx
   18060c083:	e8 f8 6b 76 01       	call   0x181d72c80
   18060c088:	48 8b 53 10          	mov    rdx,QWORD PTR [rbx+0x10]
   18060c08c:	48 8d 4c 24 70       	lea    rcx,[rsp+0x70]
   18060c091:	c6 83 50 0d 00 00 00 	mov    BYTE PTR [rbx+0xd50],0x0
   18060c098:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   18060c09b:	e8 80 22 40 00       	call   0x180a0e320
   18060c0a0:	f3 0f 10 44 24 70    	movss  xmm0,DWORD PTR [rsp+0x70]
   18060c0a6:	f3 0f 11 83 a4 0d 00 	movss  DWORD PTR [rbx+0xda4],xmm0
   18060c0ad:	00 
   18060c0ae:	48 83 c4 60          	add    rsp,0x60
   18060c0b2:	5b                   	pop    rbx
   18060c0b3:	c3                   	ret
