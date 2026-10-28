
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000069c01c <_ZN10KMissleSetD1Ev@@Base+0x6d2a>:
  69c01c:	55                   	push   rbp
  69c01d:	48 89 e5             	mov    rbp,rsp
  69c020:	41 54                	push   r12
  69c022:	53                   	push   rbx
  69c023:	48 83 ec 10          	sub    rsp,0x10
  69c027:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  69c02b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c02f:	48 89 c7             	mov    rdi,rax
  69c032:	e8 63 56 01 00       	call   6b169a <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x78b8>
  69c037:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c03b:	48 8b 15 86 1f 7f 01 	mov    rdx,QWORD PTR [rip+0x17f1f86]        # 1e8dfc8 <_ZTV6KSkill@@Base+0x26b728>
  69c042:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  69c046:	48 89 10             	mov    QWORD PTR [rax],rdx
  69c049:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c04d:	48 05 e0 80 01 00    	add    rax,0x180e0
  69c053:	48 89 c7             	mov    rdi,rax
  69c056:	e8 bf 56 01 00       	call   6b171a <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x7938>
  69c05b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c05f:	48 83 c0 08          	add    rax,0x8
  69c063:	ba 90 00 00 00       	mov    edx,0x90
  69c068:	be 00 00 00 00       	mov    esi,0x0
  69c06d:	48 89 c7             	mov    rdi,rax
  69c070:	e8 f3 f1 da ff       	call   44b268 <memset@plt>
  69c075:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c079:	48 05 98 00 00 00    	add    rax,0x98
  69c07f:	ba e0 1c 00 00       	mov    edx,0x1ce0
  69c084:	be 00 00 00 00       	mov    esi,0x0
  69c089:	48 89 c7             	mov    rdi,rax
  69c08c:	e8 d7 f1 da ff       	call   44b268 <memset@plt>
  69c091:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c095:	48 05 78 1d 00 00    	add    rax,0x1d78
  69c09b:	ba 0c 00 00 00       	mov    edx,0xc
  69c0a0:	be 00 00 00 00       	mov    esi,0x0
  69c0a5:	48 89 c7             	mov    rdi,rax
  69c0a8:	e8 bb f1 da ff       	call   44b268 <memset@plt>
  69c0ad:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c0b1:	48 05 84 1d 00 00    	add    rax,0x1d84
  69c0b7:	ba 54 00 00 00       	mov    edx,0x54
  69c0bc:	be 00 00 00 00       	mov    esi,0x0
  69c0c1:	48 89 c7             	mov    rdi,rax
  69c0c4:	e8 9f f1 da ff       	call   44b268 <memset@plt>
  69c0c9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c0cd:	48 05 d8 1d 00 00    	add    rax,0x1dd8
  69c0d3:	ba 20 76 00 00       	mov    edx,0x7620
  69c0d8:	be 00 00 00 00       	mov    esi,0x0
  69c0dd:	48 89 c7             	mov    rdi,rax
  69c0e0:	e8 83 f1 da ff       	call   44b268 <memset@plt>
  69c0e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c0e9:	48 05 f8 93 00 00    	add    rax,0x93f8
  69c0ef:	ba 54 00 00 00       	mov    edx,0x54
  69c0f4:	be 00 00 00 00       	mov    esi,0x0
  69c0f9:	48 89 c7             	mov    rdi,rax
  69c0fc:	e8 67 f1 da ff       	call   44b268 <memset@plt>
  69c101:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c105:	48 05 4c 94 00 00    	add    rax,0x944c
  69c10b:	ba 20 76 00 00       	mov    edx,0x7620
  69c110:	be 00 00 00 00       	mov    esi,0x0
  69c115:	48 89 c7             	mov    rdi,rax
  69c118:	e8 4b f1 da ff       	call   44b268 <memset@plt>
  69c11d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c121:	48 05 6c 0a 01 00    	add    rax,0x10a6c
  69c127:	ba 54 00 00 00       	mov    edx,0x54
  69c12c:	be 00 00 00 00       	mov    esi,0x0
  69c131:	48 89 c7             	mov    rdi,rax
  69c134:	e8 2f f1 da ff       	call   44b268 <memset@plt>
  69c139:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c13d:	48 05 c0 0a 01 00    	add    rax,0x10ac0
  69c143:	ba 20 76 00 00       	mov    edx,0x7620
  69c148:	be 00 00 00 00       	mov    esi,0x0
  69c14d:	48 89 c7             	mov    rdi,rax
  69c150:	e8 13 f1 da ff       	call   44b268 <memset@plt>
  69c155:	48 83 c4 10          	add    rsp,0x10
  69c159:	5b                   	pop    rbx
  69c15a:	41 5c                	pop    r12
  69c15c:	c9                   	leave
  69c15d:	c3                   	ret
  69c15e:	89 d3                	mov    ebx,edx
  69c160:	49 89 c4             	mov    r12,rax
  69c163:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  69c167:	48 89 c7             	mov    rdi,rax
  69c16a:	e8 19 52 01 00       	call   6b1388 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x75a6>
  69c16f:	4c 89 e0             	mov    rax,r12
  69c172:	48 63 d3             	movsxd rdx,ebx
  69c175:	48 89 c7             	mov    rdi,rax
  69c178:	e8 ab f6 da ff       	call   44b828 <_Unwind_Resume@plt>
