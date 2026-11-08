  6d225a:	55                   	push   rbp
  6d225b:	48 89 e5             	mov    rbp,rsp
  6d225e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d2262:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6d2265:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  6d2268:	89 4d ec             	mov    DWORD PTR [rbp-0x14],ecx
  6d226b:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  6d226f:	78 37                	js     6d22a8
  6d2271:	83 7d f4 0f          	cmp    DWORD PTR [rbp-0xc],0xf
  6d2275:	7f 31                	jg     6d22a8
  6d2277:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  6d227b:	78 2b                	js     6d22a8
  6d227d:	83 7d f0 1f          	cmp    DWORD PTR [rbp-0x10],0x1f
  6d2281:	7f 25                	jg     6d22a8
  6d2283:	8b 4d f4             	mov    ecx,DWORD PTR [rbp-0xc]
  6d2286:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  6d2289:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d228d:	48 63 d2             	movsxd rdx,edx
  6d2290:	48 63 c9             	movsxd rcx,ecx
  6d2293:	48 c1 e1 05          	shl    rcx,0x5
  6d2297:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d229b:	48 8d 8a 5c 02 00 00 	lea    rcx,[rdx+0x25c]
  6d22a2:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d22a5:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  6d22a8:	c9                   	leave
  6d22a9:	c3                   	ret
