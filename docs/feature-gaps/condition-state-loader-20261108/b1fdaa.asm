  b1fdaa:	55                   	push   rbp
  b1fdab:	48 89 e5             	mov    rbp,rsp
  b1fdae:	53                   	push   rbx
  b1fdaf:	48 81 ec 68 02 00 00 	sub    rsp,0x268
  b1fdb6:	48 89 bd f8 fd ff ff 	mov    QWORD PTR [rbp-0x208],rdi
  b1fdbd:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  b1fdc4:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  b1fdcb:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  b1fdd2:	00
  b1fdd3:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  b1fdda:	ba 00 00 00 00       	mov    edx,0x0
  b1fddf:	be 00 00 00 00       	mov    esi,0x0
  b1fde4:	48 8d 3d 4d 7f 98 00 	lea    rdi,[rip+0x987f4d]        # 14a7d38
  b1fdeb:	e8 e4 a2 43 00       	call   f5a0d4
  b1fdf0:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  b1fdf4:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  b1fdf9:	0f 84 c0 04 00 00    	je     b202bf
  b1fdff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1fe03:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fe06:	48 83 c0 28          	add    rax,0x28
  b1fe0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fe0d:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  b1fe11:	48 89 d7             	mov    rdi,rdx
  b1fe14:	ff d0                	call   rax
  b1fe16:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  b1fe19:	c7 45 e8 02 00 00 00 	mov    DWORD PTR [rbp-0x18],0x2
  b1fe20:	e9 82 04 00 00       	jmp    b202a7
  b1fe25:	48 8d 85 80 fe ff ff 	lea    rax,[rbp-0x180]
  b1fe2c:	ba 44 00 00 00       	mov    edx,0x44
  b1fe31:	be 00 00 00 00       	mov    esi,0x0
  b1fe36:	48 89 c7             	mov    rdi,rax
  b1fe39:	e8 2a b4 92 ff       	call   44b268
  b1fe3e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1fe42:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fe45:	48 83 c0 48          	add    rax,0x48
  b1fe49:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fe4c:	48 8d 95 80 fe ff ff 	lea    rdx,[rbp-0x180]
  b1fe53:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b1fe56:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b1fe5a:	41 b9 01 00 00 00    	mov    r9d,0x1
  b1fe60:	49 89 d0             	mov    r8,rdx
  b1fe63:	b9 00 00 00 00       	mov    ecx,0x0
  b1fe68:	48 8d 15 f4 7e 98 00 	lea    rdx,[rip+0x987ef4]        # 14a7d63
  b1fe6f:	48 89 df             	mov    rdi,rbx
  b1fe72:	ff d0                	call   rax
  b1fe74:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  b1fe7a:	85 c0                	test   eax,eax
  b1fe7c:	0f 8e 1d 04 00 00    	jle    b2029f
  b1fe82:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1fe86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fe89:	48 83 c0 48          	add    rax,0x48
  b1fe8d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fe90:	48 8d 95 80 fe ff ff 	lea    rdx,[rbp-0x180]
  b1fe97:	48 83 c2 04          	add    rdx,0x4
  b1fe9b:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b1fe9e:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b1fea2:	41 b9 01 00 00 00    	mov    r9d,0x1
  b1fea8:	49 89 d0             	mov    r8,rdx
  b1feab:	b9 00 00 00 00       	mov    ecx,0x0
  b1feb0:	48 8d 15 af 7e 98 00 	lea    rdx,[rip+0x987eaf]        # 14a7d66
  b1feb7:	48 89 df             	mov    rdi,rbx
  b1feba:	ff d0                	call   rax
  b1febc:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  b1fec3:	ba 40 00 00 00       	mov    edx,0x40
  b1fec8:	be 00 00 00 00       	mov    esi,0x0
  b1fecd:	48 89 c7             	mov    rdi,rax
  b1fed0:	e8 93 b3 92 ff       	call   44b268
  b1fed5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1fed9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fedc:	48 83 c0 30          	add    rax,0x30
  b1fee0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1fee3:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  b1feea:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b1feed:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b1fef1:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  b1fef8:	41 b9 40 00 00 00    	mov    r9d,0x40
  b1fefe:	49 89 d0             	mov    r8,rdx
  b1ff01:	48 8d 0d 69 7e 98 00 	lea    rcx,[rip+0x987e69]        # 14a7d71
  b1ff08:	48 8d 15 63 7e 98 00 	lea    rdx,[rip+0x987e63]        # 14a7d72
  b1ff0f:	48 89 df             	mov    rdi,rbx
  b1ff12:	ff d0                	call   rax
  b1ff14:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  b1ff1b:	48 8b 85 f8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x208]
  b1ff22:	48 89 d6             	mov    rsi,rdx
  b1ff25:	48 89 c7             	mov    rdi,rax
  b1ff28:	e8 2b 04 00 00       	call   b20358
  b1ff2d:	89 85 88 fe ff ff    	mov    DWORD PTR [rbp-0x178],eax
  b1ff33:	8b 85 88 fe ff ff    	mov    eax,DWORD PTR [rbp-0x178]
  b1ff39:	83 f8 01             	cmp    eax,0x1
  b1ff3c:	0f 8f 60 03 00 00    	jg     b202a2
  b1ff42:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1ff46:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1ff49:	48 83 c0 48          	add    rax,0x48
  b1ff4d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1ff50:	48 8d 95 80 fe ff ff 	lea    rdx,[rbp-0x180]
  b1ff57:	48 83 c2 0c          	add    rdx,0xc
  b1ff5b:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b1ff5e:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b1ff62:	41 b9 01 00 00 00    	mov    r9d,0x1
  b1ff68:	49 89 d0             	mov    r8,rdx
  b1ff6b:	b9 00 00 00 00       	mov    ecx,0x0
  b1ff70:	48 8d 15 05 7e 98 00 	lea    rdx,[rip+0x987e05]        # 14a7d7c
  b1ff77:	48 89 df             	mov    rdi,rbx
  b1ff7a:	ff d0                	call   rax
  b1ff7c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1ff80:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1ff83:	48 83 c0 48          	add    rax,0x48
  b1ff87:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1ff8a:	48 8d 95 80 fe ff ff 	lea    rdx,[rbp-0x180]
  b1ff91:	48 83 c2 10          	add    rdx,0x10
  b1ff95:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b1ff98:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b1ff9c:	41 b9 01 00 00 00    	mov    r9d,0x1
  b1ffa2:	49 89 d0             	mov    r8,rdx
  b1ffa5:	b9 00 00 00 00       	mov    ecx,0x0
  b1ffaa:	48 8d 15 dd 7d 98 00 	lea    rdx,[rip+0x987ddd]        # 14a7d8e
  b1ffb1:	48 89 df             	mov    rdi,rbx
  b1ffb4:	ff d0                	call   rax
  b1ffb6:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  b1ffbd:	e9 f0 01 00 00       	jmp    b201b2
  b1ffc2:	c7 85 1c ff ff ff 00 	mov    DWORD PTR [rbp-0xe4],0x0
  b1ffc9:	00 00 00
  b1ffcc:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b1ffcf:	8d 50 01             	lea    edx,[rax+0x1]
  b1ffd2:	48 8d 85 00 fe ff ff 	lea    rax,[rbp-0x200]
  b1ffd9:	48 8d 35 c0 7d 98 00 	lea    rsi,[rip+0x987dc0]        # 14a7da0
  b1ffe0:	48 89 c7             	mov    rdi,rax
  b1ffe3:	b8 00 00 00 00       	mov    eax,0x0
  b1ffe8:	e8 cb bf 92 ff       	call   44bfb8
  b1ffed:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  b1fff4:	ba 40 00 00 00       	mov    edx,0x40
  b1fff9:	be 00 00 00 00       	mov    esi,0x0
  b1fffe:	48 89 c7             	mov    rdi,rax
  b20001:	e8 62 b2 92 ff       	call   44b268
  b20006:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2000a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b2000d:	48 83 c0 30          	add    rax,0x30
  b20011:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b20014:	48 8d 8d d0 fe ff ff 	lea    rcx,[rbp-0x130]
  b2001b:	48 8d 95 00 fe ff ff 	lea    rdx,[rbp-0x200]
  b20022:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b20025:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b20029:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  b20030:	41 b9 40 00 00 00    	mov    r9d,0x40
  b20036:	49 89 c8             	mov    r8,rcx
  b20039:	48 8d 0d 31 7d 98 00 	lea    rcx,[rip+0x987d31]        # 14a7d71
  b20040:	48 89 df             	mov    rdi,rbx
  b20043:	ff d0                	call   rax
  b20045:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  b20048:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  b2004f:	48 89 c6             	mov    rsi,rax
  b20052:	48 8b 05 8f c9 36 01 	mov    rax,QWORD PTR [rip+0x136c98f]        # 1e8c9e8
  b20059:	48 8d 78 38          	lea    rdi,[rax+0x38]
  b2005d:	e8 72 f2 be ff       	call   70f2d4
  b20062:	89 c1                	mov    ecx,eax
  b20064:	48 63 d3             	movsxd rdx,ebx
  b20067:	48 89 d0             	mov    rax,rdx
  b2006a:	48 01 c0             	add    rax,rax
  b2006d:	48 01 d0             	add    rax,rdx
  b20070:	48 c1 e0 02          	shl    rax,0x2
  b20074:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  b20078:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  b2007c:	48 2d 60 01 00 00    	sub    rax,0x160
  b20082:	89 48 04             	mov    DWORD PTR [rax+0x4],ecx
  b20085:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b20088:	48 63 d0             	movsxd rdx,eax
  b2008b:	48 89 d0             	mov    rax,rdx
  b2008e:	48 01 c0             	add    rax,rax
  b20091:	48 01 d0             	add    rax,rdx
  b20094:	48 c1 e0 02          	shl    rax,0x2
  b20098:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  b2009c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  b200a0:	48 2d 60 01 00 00    	sub    rax,0x160
  b200a6:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  b200a9:	85 c0                	test   eax,eax
  b200ab:	0f 8e 12 01 00 00    	jle    b201c3
  b200b1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b200b4:	8d 50 01             	lea    edx,[rax+0x1]
  b200b7:	48 8d 85 00 fe ff ff 	lea    rax,[rbp-0x200]
  b200be:	48 8d 35 e8 7c 98 00 	lea    rsi,[rip+0x987ce8]        # 14a7dad
  b200c5:	48 89 c7             	mov    rdi,rax
  b200c8:	b8 00 00 00 00       	mov    eax,0x0
  b200cd:	e8 e6 be 92 ff       	call   44bfb8
  b200d2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b200d6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b200d9:	48 83 c0 48          	add    rax,0x48
  b200dd:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  b200e0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b200e3:	48 8d 8d 80 fe ff ff 	lea    rcx,[rbp-0x180]
  b200ea:	48 63 d0             	movsxd rdx,eax
  b200ed:	48 89 d0             	mov    rax,rdx
  b200f0:	48 01 c0             	add    rax,rax
  b200f3:	48 01 d0             	add    rax,rdx
  b200f6:	48 c1 e0 02          	shl    rax,0x2
  b200fa:	48 83 c0 10          	add    rax,0x10
  b200fe:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b20102:	48 8d 48 08          	lea    rcx,[rax+0x8]
  b20106:	48 8d 95 00 fe ff ff 	lea    rdx,[rbp-0x200]
  b2010d:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b20110:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b20114:	41 b9 01 00 00 00    	mov    r9d,0x1
  b2011a:	49 89 c8             	mov    r8,rcx
  b2011d:	b9 00 00 00 00       	mov    ecx,0x0
  b20122:	48 89 c7             	mov    rdi,rax
  b20125:	ff d3                	call   rbx
  b20127:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b2012a:	8d 50 01             	lea    edx,[rax+0x1]
  b2012d:	48 8d 85 00 fe ff ff 	lea    rax,[rbp-0x200]
  b20134:	48 8d 35 85 7c 98 00 	lea    rsi,[rip+0x987c85]        # 14a7dc0
  b2013b:	48 89 c7             	mov    rdi,rax
  b2013e:	b8 00 00 00 00       	mov    eax,0x0
  b20143:	e8 70 be 92 ff       	call   44bfb8
  b20148:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b2014c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b2014f:	48 83 c0 48          	add    rax,0x48
  b20153:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b20156:	48 8d 8d 1c ff ff ff 	lea    rcx,[rbp-0xe4]
  b2015d:	48 8d 95 00 fe ff ff 	lea    rdx,[rbp-0x200]
  b20164:	8b 75 e8             	mov    esi,DWORD PTR [rbp-0x18]
  b20167:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b2016b:	41 b9 01 00 00 00    	mov    r9d,0x1
  b20171:	49 89 c8             	mov    r8,rcx
  b20174:	b9 01 00 00 00       	mov    ecx,0x1
  b20179:	48 89 df             	mov    rdi,rbx
  b2017c:	ff d0                	call   rax
  b2017e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b20181:	8b 95 1c ff ff ff    	mov    edx,DWORD PTR [rbp-0xe4]
  b20187:	83 fa 01             	cmp    edx,0x1
  b2018a:	0f 94 c1             	sete   cl
  b2018d:	48 63 d0             	movsxd rdx,eax
  b20190:	48 89 d0             	mov    rax,rdx
  b20193:	48 01 c0             	add    rax,rax
  b20196:	48 01 d0             	add    rax,rdx
  b20199:	48 c1 e0 02          	shl    rax,0x2
  b2019d:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  b201a1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  b201a5:	48 2d 60 01 00 00    	sub    rax,0x160
  b201ab:	88 48 0c             	mov    BYTE PTR [rax+0xc],cl
  b201ae:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  b201b2:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  b201b6:	0f 9e c0             	setle  al
  b201b9:	84 c0                	test   al,al
  b201bb:	0f 85 01 fe ff ff    	jne    b1ffc2
  b201c1:	eb 01                	jmp    b201c4
  b201c3:	90                   	nop
  b201c4:	8b 95 80 fe ff ff    	mov    edx,DWORD PTR [rbp-0x180]
  b201ca:	48 8d 45 80          	lea    rax,[rbp-0x80]
  b201ce:	48 8b 8d 80 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x180]
  b201d5:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  b201d9:	48 8b 8d 88 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x178]
  b201e0:	48 89 4c 24 08       	mov    QWORD PTR [rsp+0x8],rcx
  b201e5:	48 8b 8d 90 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x170]
  b201ec:	48 89 4c 24 10       	mov    QWORD PTR [rsp+0x10],rcx
  b201f1:	48 8b 8d 98 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x168]
  b201f8:	48 89 4c 24 18       	mov    QWORD PTR [rsp+0x18],rcx
  b201fd:	48 8b 8d a0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x160]
  b20204:	48 89 4c 24 20       	mov    QWORD PTR [rsp+0x20],rcx
  b20209:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  b20210:	48 89 4c 24 28       	mov    QWORD PTR [rsp+0x28],rcx
  b20215:	48 8b 8d b0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x150]
  b2021c:	48 89 4c 24 30       	mov    QWORD PTR [rsp+0x30],rcx
  b20221:	48 8b 8d b8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x148]
  b20228:	48 89 4c 24 38       	mov    QWORD PTR [rsp+0x38],rcx
  b2022d:	8b 8d c0 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x140]
  b20233:	89 4c 24 40          	mov    DWORD PTR [rsp+0x40],ecx
  b20237:	89 d6                	mov    esi,edx
  b20239:	48 89 c7             	mov    rdi,rax
  b2023c:	e8 2b 67 00 00       	call   b2696c
  b20241:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  b20245:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  b2024c:	48 89 d6             	mov    rsi,rdx
  b2024f:	48 89 c7             	mov    rdi,rax
  b20252:	e8 41 67 00 00       	call   b26998
  b20257:	48 8b 85 f8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x208]
  b2025e:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  b20265:	48 89 d6             	mov    rsi,rdx
  b20268:	48 89 c7             	mov    rdi,rax
  b2026b:	e8 90 67 00 00       	call   b26a00
  b20270:	48 89 c1             	mov    rcx,rax
  b20273:	89 d0                	mov    eax,edx
  b20275:	48 89 8d e0 fd ff ff 	mov    QWORD PTR [rbp-0x220],rcx
  b2027c:	89 85 e8 fd ff ff    	mov    DWORD PTR [rbp-0x218],eax
  b20282:	48 8b 85 e0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x220]
  b20289:	48 89 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rax
  b20290:	0f b6 85 e8 fd ff ff 	movzx  eax,BYTE PTR [rbp-0x218]
  b20297:	88 85 28 ff ff ff    	mov    BYTE PTR [rbp-0xd8],al
  b2029d:	eb 04                	jmp    b202a3
  b2029f:	90                   	nop
  b202a0:	eb 01                	jmp    b202a3
  b202a2:	90                   	nop
  b202a3:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  b202a7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  b202aa:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  b202ad:	0f 9e c0             	setle  al
  b202b0:	84 c0                	test   al,al
  b202b2:	0f 85 6d fb ff ff    	jne    b1fe25
  b202b8:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  b202bf:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  b202c4:	74 1f                	je     b202e5
  b202c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b202ca:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b202cd:	48 83 c0 08          	add    rax,0x8
  b202d1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b202d4:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  b202d8:	48 89 d7             	mov    rdi,rdx
  b202db:	ff d0                	call   rax
  b202dd:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  b202e4:	00
  b202e5:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  b202e8:	48 81 c4 68 02 00 00 	add    rsp,0x268
  b202ef:	5b                   	pop    rbx
  b202f0:	c9                   	leave
  b202f1:	c3                   	ret
