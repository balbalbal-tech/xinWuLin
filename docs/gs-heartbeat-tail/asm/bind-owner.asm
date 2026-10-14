
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000606d74:
  606d74:	55                   	push   rbp
  606d75:	48 89 e5             	mov    rbp,rsp
  606d78:	48 83 ec 10          	sub    rsp,0x10
  606d7c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  606d80:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  606d84:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606d88:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  606d8c:	48 89 90 90 0a 00 00 	mov    QWORD PTR [rax+0xa90],rdx
  606d93:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606d97:	ba cc 07 00 00       	mov    edx,0x7cc
  606d9c:	be 00 00 00 00       	mov    esi,0x0
  606da1:	48 89 c7             	mov    rdi,rax
  606da4:	e8 bf 44 e4 ff       	call   44b268
  606da9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606dad:	c7 80 c0 09 00 00 00 	mov    DWORD PTR [rax+0x9c0],0x0
  606db4:	00 00 00 
  606db7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606dbb:	c7 80 c4 09 00 00 00 	mov    DWORD PTR [rax+0x9c4],0x0
  606dc2:	00 00 00 
  606dc5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606dc9:	48 05 c8 09 00 00    	add    rax,0x9c8
  606dcf:	ba 04 00 00 00       	mov    edx,0x4
  606dd4:	be 00 00 00 00       	mov    esi,0x0
  606dd9:	48 89 c7             	mov    rdi,rax
  606ddc:	e8 87 44 e4 ff       	call   44b268
  606de1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606de5:	48 05 18 0c 00 00    	add    rax,0xc18
  606deb:	ba 40 00 00 00       	mov    edx,0x40
  606df0:	be 00 00 00 00       	mov    esi,0x0
  606df5:	48 89 c7             	mov    rdi,rax
  606df8:	e8 6b 44 e4 ff       	call   44b268
  606dfd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e01:	48 05 58 0c 00 00    	add    rax,0xc58
  606e07:	ba 50 00 00 00       	mov    edx,0x50
  606e0c:	be 00 00 00 00       	mov    esi,0x0
  606e11:	48 89 c7             	mov    rdi,rax
  606e14:	e8 4f 44 e4 ff       	call   44b268
  606e19:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e1d:	48 05 a8 0c 00 00    	add    rax,0xca8
  606e23:	ba 2c 00 00 00       	mov    edx,0x2c
  606e28:	be 00 00 00 00       	mov    esi,0x0
  606e2d:	48 89 c7             	mov    rdi,rax
  606e30:	e8 33 44 e4 ff       	call   44b268
  606e35:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e39:	48 05 28 0b 00 00    	add    rax,0xb28
  606e3f:	ba 28 00 00 00       	mov    edx,0x28
  606e44:	be 00 00 00 00       	mov    esi,0x0
  606e49:	48 89 c7             	mov    rdi,rax
  606e4c:	e8 17 44 e4 ff       	call   44b268
  606e51:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e55:	c7 80 50 0b 00 00 00 	mov    DWORD PTR [rax+0xb50],0x0
  606e5c:	00 00 00 
  606e5f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e63:	c7 80 54 0b 00 00 f6 	mov    DWORD PTR [rax+0xb54],0xfffffff6
  606e6a:	ff ff ff 
  606e6d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e71:	48 05 d0 09 00 00    	add    rax,0x9d0
  606e77:	48 89 c7             	mov    rdi,rax
  606e7a:	e8 a7 ff 00 00       	call   616e26
  606e7f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e83:	48 05 00 0a 00 00    	add    rax,0xa00
  606e89:	48 89 c7             	mov    rdi,rax
  606e8c:	e8 95 ff 00 00       	call   616e26
  606e91:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606e95:	c6 80 d4 0c 00 00 01 	mov    BYTE PTR [rax+0xcd4],0x1
  606e9c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606ea0:	c7 80 60 0a 00 00 ff 	mov    DWORD PTR [rax+0xa60],0xffffffff
  606ea7:	ff ff ff 
  606eaa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606eae:	c7 80 64 0a 00 00 00 	mov    DWORD PTR [rax+0xa64],0x0
  606eb5:	00 00 00 
  606eb8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606ebc:	c7 80 68 0a 00 00 00 	mov    DWORD PTR [rax+0xa68],0x0
  606ec3:	00 00 00 
  606ec6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  606eca:	48 8d 90 70 0a 00 00 	lea    rdx,[rax+0xa70]
  606ed1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  606ed5:	48 89 c6             	mov    rsi,rax
  606ed8:	48 89 d7             	mov    rdi,rdx
  606edb:	e8 5c 03 51 00       	call   b1723c
  606ee0:	c9                   	leave
  606ee1:	c3                   	ret
