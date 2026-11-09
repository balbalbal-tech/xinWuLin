
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

000000000070f8fd <.data+0x30f8fd>:
  70f8fd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70f901:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f908:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  70f90e:	b9 00 00 00 00       	mov    ecx,0x0
  70f913:	89 c2                	mov    edx,eax
  70f915:	be 27 01 00 00       	mov    esi,0x127
  70f91a:	48 89 df             	mov    rdi,rbx
  70f91d:	e8 be b2 ef ff       	call   0x60abe0
  70f922:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70f926:	48 05 c0 01 00 00    	add    rax,0x1c0
  70f92c:	b9 00 00 00 00       	mov    ecx,0x0
  70f931:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  70f934:	be 28 01 00 00       	mov    esi,0x128
  70f939:	48 89 c7             	mov    rdi,rax
  70f93c:	e8 9f b2 ef ff       	call   0x60abe0
  70f941:	8b 85 3c f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c4]
  70f947:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70f94b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  70f952:	b9 00 00 00 00       	mov    ecx,0x0
  70f957:	89 c2                	mov    edx,eax
  70f959:	be 29 01 00 00       	mov    esi,0x129
  70f95e:	48 89 df             	mov    rdi,rbx
  70f961:	e8 7a b2 ef ff       	call   0x60abe0
  70f966:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70f96b:	74 0e                	je     0x70f97b
  70f96d:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70f971:	48 89 c7             	mov    rdi,rax
  70f974:	e8 43 4f dc ff       	call   0x4d48bc
  70f979:	eb 05                	jmp    0x70f980
  70f97b:	b8 00 00 00 00       	mov    eax,0x0
  70f980:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70f984:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  70f98b:	b9 00 00 00 00       	mov    ecx,0x0
  70f990:	89 c2                	mov    edx,eax
  70f992:	be 2a 01 00 00       	mov    esi,0x12a
  70f997:	48 89 df             	mov    rdi,rbx
  70f99a:	e8 41 b2 ef ff       	call   0x60abe0
  70f99f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70f9a3:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f9aa:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  70f9ad:	b9 00 00 00 00       	mov    ecx,0x0
  70f9b2:	89 c2                	mov    edx,eax
  70f9b4:	be 2b 01 00 00       	mov    esi,0x12b
  70f9b9:	48 89 df             	mov    rdi,rbx
  70f9bc:	e8 1f b2 ef ff       	call   0x60abe0
