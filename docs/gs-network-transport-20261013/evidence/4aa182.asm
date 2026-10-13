Disassembly of section .text:

00000000004aa182:
  4aa182:	55                   	push   rbp
  4aa183:	48 89 e5             	mov    rbp,rsp
  4aa186:	48 83 ec 10          	sub    rsp,0x10
  4aa18a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4aa18e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa192:	48 89 c7             	mov    rdi,rax
  4aa195:	e8 9a 1a 00 00       	call   4abc34
  4aa19a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa19e:	48 8b 15 b3 f8 9d 01 	mov    rdx,QWORD PTR [rip+0x19df8b3]        # 1e89a58
  4aa1a5:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  4aa1a9:	48 89 10             	mov    QWORD PTR [rax],rdx
  4aa1ac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa1b0:	48 c7 40 20 01 00 00 	mov    QWORD PTR [rax+0x20],0x1
  4aa1b7:	00 
  4aa1b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa1bc:	48 83 c0 40          	add    rax,0x40
  4aa1c0:	ba 10 00 00 00       	mov    edx,0x10
  4aa1c5:	be 00 00 00 00       	mov    esi,0x0
  4aa1ca:	48 89 c7             	mov    rdi,rax
  4aa1cd:	e8 96 10 fa ff       	call   44b268
  4aa1d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa1d6:	c7 40 28 ff ff ff ff 	mov    DWORD PTR [rax+0x28],0xffffffff
  4aa1dd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa1e1:	48 c7 40 30 ff ff ff 	mov    QWORD PTR [rax+0x30],0xffffffffffffffff
  4aa1e8:	ff 
  4aa1e9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa1ed:	48 c7 40 38 ff ff ff 	mov    QWORD PTR [rax+0x38],0xffffffffffffffff
  4aa1f4:	ff 
  4aa1f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa1f9:	48 c7 40 50 00 00 00 	mov    QWORD PTR [rax+0x50],0x0
  4aa200:	00 
  4aa201:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa205:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  4aa20c:	00 
  4aa20d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa211:	c7 40 60 00 00 00 00 	mov    DWORD PTR [rax+0x60],0x0
  4aa218:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa21c:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  4aa223:	00 
  4aa224:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa228:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  4aa22f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa233:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  4aa23a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa23e:	c7 40 78 00 00 00 00 	mov    DWORD PTR [rax+0x78],0x0
  4aa245:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa249:	c7 40 7c 00 00 00 00 	mov    DWORD PTR [rax+0x7c],0x0
  4aa250:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa254:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0x0
  4aa25b:	00 00 00 00 
  4aa25f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa263:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  4aa26a:	00 00 00 00 
  4aa26e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa272:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4aa279:	00 
  4aa27a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa27e:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4aa285:	00 
  4aa286:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa28a:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  4aa291:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa295:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  4aa29c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4aa2a0:	48 c7 80 90 00 00 00 	mov    QWORD PTR [rax+0x90],0x4
  4aa2a7:	04 00 00 00 
  4aa2ab:	c9                   	leave
  4aa2ac:	c3                   	ret
