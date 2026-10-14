
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e6104 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6e76>:
  7e6104:	55                   	push   rbp
  7e6105:	48 89 e5             	mov    rbp,rsp
  7e6108:	48 83 ec 10          	sub    rsp,0x10
  7e610c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e6110:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6114:	48 89 c7             	mov    rdi,rax
  7e6117:	e8 0e 00 00 00       	call   7e612a <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6e9c>
  7e611c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6120:	c6 80 00 08 04 00 00 	mov    BYTE PTR [rax+0x40800],0x0
  7e6127:	c9                   	leave
  7e6128:	c3                   	ret
  7e6129:	90                   	nop
  7e612a:	55                   	push   rbp
  7e612b:	48 89 e5             	mov    rbp,rsp
  7e612e:	48 83 ec 10          	sub    rsp,0x10
  7e6132:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e6136:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e613a:	48 89 c7             	mov    rdi,rax
  7e613d:	e8 12 00 00 00       	call   7e6154 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6ec6>
  7e6142:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6146:	48 c7 80 08 08 04 00 	mov    QWORD PTR [rax+0x40808],0x0
  7e614d:	00 00 00 00 
  7e6151:	c9                   	leave
  7e6152:	c3                   	ret
  7e6153:	90                   	nop
  7e6154:	55                   	push   rbp
  7e6155:	48 89 e5             	mov    rbp,rsp
  7e6158:	48 83 ec 10          	sub    rsp,0x10
  7e615c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e6160:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6164:	ba 00 00 04 00       	mov    edx,0x40000
  7e6169:	be 00 00 00 00       	mov    esi,0x0
  7e616e:	48 89 c7             	mov    rdi,rax
  7e6171:	e8 f2 50 c6 ff       	call   44b268 <memset@plt>
  7e6176:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e617a:	48 05 00 00 04 00    	add    rax,0x40000
  7e6180:	ba 00 08 00 00       	mov    edx,0x800
  7e6185:	be 00 00 00 00       	mov    esi,0x0
  7e618a:	48 89 c7             	mov    rdi,rax
  7e618d:	e8 d6 50 c6 ff       	call   44b268 <memset@plt>
  7e6192:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6196:	c6 80 00 08 04 00 00 	mov    BYTE PTR [rax+0x40800],0x0
  7e619d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e61a1:	c6 80 01 08 04 00 01 	mov    BYTE PTR [rax+0x40801],0x1
  7e61a8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e61ac:	c7 80 04 08 04 00 00 	mov    DWORD PTR [rax+0x40804],0x0
  7e61b3:	00 00 00 
  7e61b6:	c9                   	leave
  7e61b7:	c3                   	ret
  7e61b8:	55                   	push   rbp
  7e61b9:	48 89 e5             	mov    rbp,rsp
  7e61bc:	48 83 ec 10          	sub    rsp,0x10
  7e61c0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e61c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e61c8:	48 05 00 00 04 00    	add    rax,0x40000
  7e61ce:	ba 00 08 00 00       	mov    edx,0x800
  7e61d3:	be 00 00 00 00       	mov    esi,0x0
  7e61d8:	48 89 c7             	mov    rdi,rax
  7e61db:	e8 88 50 c6 ff       	call   44b268 <memset@plt>
  7e61e0:	c9                   	leave
  7e61e1:	c3                   	ret
